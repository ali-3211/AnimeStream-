document.querySelectorAll("form[data-confirm]").forEach(form => {
    form.addEventListener("submit", async e => {
        e.preventDefault();
        if (await askConfirm(form.dataset.confirm))
            form.submit();
    });
});

document.querySelectorAll("select[data-submit]").forEach(select => {
    const oldValue = select.value;

    select.addEventListener("change", async () => {
        if (await askConfirm(select.dataset.confirm))
            select.form.submit();
        else
            select.value = oldValue;
    });
});

document.querySelectorAll(".drop").forEach(drop => {
    const input = drop.querySelector("input");

    ["dragenter", "dragover"].forEach(name => drop.addEventListener(name, () => drop.classList.add("is-over")));
    ["dragleave", "drop"].forEach(name => drop.addEventListener(name, () => drop.classList.remove("is-over")));

    if (input.hasAttribute("data-preview"))
        input.addEventListener("change", () => showPreview(input));
});

function showPreview(input) {
    const image = input.closest(".drop").querySelector("img");
    const file = input.files[0];

    if (file) {
        image.src = URL.createObjectURL(file);
        image.hidden = false;
    }
}

const aniList = document.getElementById("anilist");

if (aniList) {
    const list = aniList.querySelector("ul");
    const form = document.querySelector("form.form");
    const field = name => form.querySelector("[name=" + name + "]");

    aniList.querySelector("form").addEventListener("submit", async e => {
        e.preventDefault();
        const button = e.target.querySelector("button");
        button.disabled = true;

        try {
            const response = await fetch("/Admin/Anime/Find?search=" + encodeURIComponent(e.target.querySelector("input").value));
            const data = await response.json();
            if (!response.ok)
                throw new Error(data.message);

            list.replaceChildren(...data.map(createItem));
            if (data.length === 0)
                showToast("Belə anime tapılmadı", true);
        } catch (error) {
            showToast(error.message || "Axtarış alınmadı", true);
        }

        button.disabled = false;
    });

    function createItem(anime) {
        const item = document.createElement("li");
        item.innerHTML = '<button type="button"><img alt="" /><strong></strong><small></small></button>';
        item.querySelector("img").src = anime.posterUrl;
        item.querySelector("strong").textContent = anime.title;
        item.querySelector("small").textContent = anime.releaseYear || "";
        item.querySelector("button").addEventListener("click", () => fillForm(anime));
        return item;
    }

    function fillForm(anime) {
        const statuses = { 1: "Ongoing", 2: "Completed", 3: "Upcoming" };

        field("Title").value = anime.title;
        field("ReleaseYear").value = anime.releaseYear || field("ReleaseYear").value;
        field("Rating").value = anime.rating;
        field("Status").value = statuses[anime.status];
        field("Color").value = anime.color;
        field("TrailerId").value = anime.trailerId || "";
        field("PosterUrl").value = anime.posterUrl;
        field("BannerUrl").value = anime.bannerUrl || "";

        [[".drop-poster img", anime.posterUrl], [".drop-banner img", anime.bannerUrl]].forEach(([name, url]) => {
            const image = form.querySelector(name);
            image.hidden = !url;
            if (url)
                image.src = url;
        });

        form.querySelectorAll("[name=GenreIds]").forEach(input => {
            input.checked = anime.genres.includes(input.nextElementSibling.textContent);
        });

        const studio = [...field("StudioId").options].find(x => anime.studio && x.textContent.toLowerCase() === anime.studio.toLowerCase());
        field("StudioId").value = studio ? studio.value : "0";

        if (!studio && anime.studio)
            showToast("\"" + anime.studio + "\" studiyası siyahıda yoxdur, əvvəl Studiyalar bölməsində əlavə et", true);

        field("Description").focus();
    }
}

const colorBtn = document.querySelector("[data-pick-color]");

if (colorBtn) {
    const poster = document.querySelector(".drop-poster img");
    poster.crossOrigin = poster.src.startsWith("http") && !poster.src.startsWith(location.origin) ? "anonymous" : null;
    const color = document.querySelector("[name=Color]");

    colorBtn.addEventListener("click", () => {
        if (poster.hidden) {
            showToast("Əvvəl poster seç", true);
            return;
        }

        const canvas = document.createElement("canvas");
        canvas.width = canvas.height = 40;
        const context = canvas.getContext("2d");
        context.drawImage(poster, 0, 0, 40, 40);

        const pixels = context.getImageData(0, 0, 40, 40).data;
        const groups = {};

        for (let i = 0; i < pixels.length; i += 4) {
            const [r, g, b] = [pixels[i], pixels[i + 1], pixels[i + 2]];
            const max = Math.max(r, g, b);
            const score = (max - Math.min(r, g, b)) * max / 255;
            const key = [r >> 5, g >> 5, b >> 5].join();

            groups[key] = groups[key] || { score: 0, r, g, b };
            groups[key].score += score > 40 ? score : 0;
        }

        const best = Object.values(groups).sort((a, b) => b.score - a.score)[0];
        const scale = 255 / Math.max(best.r, best.g, best.b, 1);
        color.value = "#" + [best.r, best.g, best.b].map(x => Math.round(Math.min(255, x * scale)).toString(16).padStart(2, "0")).join("");
    });
}

const episodeForm = document.getElementById("episodeForm");

if (episodeForm) {
    const videoInput = episodeForm.querySelector("[name=Video]");
    const thumbInput = episodeForm.querySelector("[name=Thumbnail]");
    const duration = episodeForm.querySelector("[name=DurationSeconds]");
    const video = episodeForm.querySelector("video");
    const fileText = episodeForm.querySelector("[data-file]");
    const errorBox = episodeForm.querySelector("[data-error]");
    const upload = episodeForm.querySelector("[data-upload]");
    const submitBtn = episodeForm.querySelector("[type=submit]");
    let isOwnThumb = false;

    thumbInput.addEventListener("change", () => isOwnThumb = thumbInput.files.length > 0);

    videoInput.addEventListener("change", () => {
        const file = videoInput.files[0];
        if (!file)
            return;

        fileText.textContent = file.name + ", " + (file.size / 1024 / 1024).toFixed(1) + " MB";
        video.src = URL.createObjectURL(file);
        video.hidden = false;
    });

    video.addEventListener("loadedmetadata", () => {
        if (!Number.isFinite(video.duration))
            return;

        duration.value = Math.round(video.duration);
        video.currentTime = Math.min(video.duration * .3, 60);
    });

    video.addEventListener("seeked", () => {
        if (isOwnThumb || !video.videoWidth)
            return;

        const canvas = document.createElement("canvas");
        canvas.width = 640;
        canvas.height = Math.round(640 * video.videoHeight / video.videoWidth);
        canvas.getContext("2d").drawImage(video, 0, 0, canvas.width, canvas.height);

        canvas.toBlob(blob => {
            const files = new DataTransfer();
            files.items.add(new File([blob], "thumbnail.jpg", { type: "image/jpeg" }));
            thumbInput.files = files.files;
            showPreview(thumbInput);
        }, "image/jpeg", .85);
    });

    function showError(text) {
        errorBox.textContent = text;
        errorBox.hidden = false;
        upload.hidden = true;
        submitBtn.disabled = false;
        errorBox.scrollIntoView({ block: "center" });
    }

    episodeForm.addEventListener("submit", e => {
        e.preventDefault();
        errorBox.hidden = true;

        if (episodeForm.dataset.new && videoInput.files.length === 0 && !episodeForm.querySelector("[name=YouTubeId]").value) {
            showError("Video faylı seç və ya YouTube kodunu yaz");
            return;
        }

        const request = new XMLHttpRequest();
        request.open("POST", episodeForm.action);
        request.setRequestHeader("X-Requested-With", "XMLHttpRequest");

        request.upload.addEventListener("progress", p => {
            const percent = Math.round(p.loaded * 100 / p.total);
            upload.querySelector(".upload-bar span").style.width = percent + "%";
            upload.querySelector(".upload-text").textContent = percent < 100 ? percent + "%" : "Yadda saxlanır";
        });

        request.addEventListener("load", () => {
            let data = null;

            try {
                data = JSON.parse(request.responseText);
            } catch {
                data = null;
            }

            if (request.status === 200 && data && data.redirectUrl)
                location.href = data.redirectUrl;
            else if (request.status === 401)
                showError("Sessiya bitib, yenidən daxil ol");
            else
                showError(data && data.message ? data.message : "Yükləmə alınmadı, yenidən yoxla");
        });
        request.addEventListener("error", () => showError("Əlaqə kəsildi, yenidən yoxla"));

        submitBtn.disabled = true;
        upload.hidden = false;
        request.send(new FormData(episodeForm));
    });

    addEventListener("beforeunload", e => {
        if (submitBtn.disabled && upload.querySelector(".upload-text").textContent !== "Yadda saxlanır")
            e.preventDefault();
    });
}
