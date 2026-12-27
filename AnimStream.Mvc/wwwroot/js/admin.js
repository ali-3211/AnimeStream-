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

        if (episodeForm.dataset.new && videoInput.files.length === 0) {
            showError("Video faylı seç");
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
