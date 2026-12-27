const csrfToken = document.querySelector("meta[name=csrf-token]").content;

function showToast(text, isError) {
    const toast = document.createElement("p");
    toast.className = isError ? "toast toast-error" : "toast";
    toast.textContent = text;
    document.getElementById("toasts").append(toast);
    hideToast(toast);
}

function hideToast(toast) {
    setTimeout(() => toast.classList.add("is-leaving"), 4000);
    setTimeout(() => toast.remove(), 4400);
}

async function post(url, data) {
    const response = await fetch(url, {
        method: "POST",
        headers: {
            "RequestVerificationToken": csrfToken,
            "X-Requested-With": "XMLHttpRequest"
        },
        body: new URLSearchParams(data || {})
    });

    if (response.status === 401) {
        location.href = "/Account/Login?returnUrl=" + encodeURIComponent(location.pathname + location.search);
        return null;
    }

    if (!response.ok) {
        const error = await response.json().catch(() => null);
        throw new Error(error && error.message ? error.message : "Alınmadı, yenidən yoxla");
    }

    return response;
}

function askConfirm(text) {
    return new Promise(resolve => {
        const dialog = document.createElement("dialog");
        dialog.className = "dialog";
        dialog.innerHTML = '<p></p><div><button class="btn btn-small btn-ghost" value="no">Yox</button><button class="btn btn-small" value="yes">Bəli</button></div>';
        dialog.querySelector("p").textContent = text;

        dialog.addEventListener("click", e => {
            if (e.target.value)
                dialog.close(e.target.value);
        });
        dialog.addEventListener("close", () => {
            resolve(dialog.returnValue === "yes");
            dialog.remove();
        });

        document.body.append(dialog);
        dialog.showModal();
    });
}

document.querySelectorAll(".toast").forEach(hideToast);

const header = document.getElementById("header");

if (header) {
    const checkScroll = () => header.classList.toggle("is-solid", scrollY > 40);
    addEventListener("scroll", checkScroll, { passive: true });
    checkScroll();

    const menuBtn = document.getElementById("menuBtn");
    menuBtn.addEventListener("click", () => {
        const isOpen = header.classList.toggle("is-open");
        menuBtn.setAttribute("aria-expanded", isOpen);
    });
}

const userMenu = document.getElementById("userMenu");

if (userMenu) {
    const button = userMenu.querySelector("button");
    const toggle = isOpen => {
        userMenu.classList.toggle("is-open", isOpen);
        button.setAttribute("aria-expanded", isOpen);
    };

    button.addEventListener("click", () => toggle(!userMenu.classList.contains("is-open")));
    document.addEventListener("click", e => {
        if (!userMenu.contains(e.target))
            toggle(false);
    });
    document.addEventListener("keydown", e => {
        if (e.key === "Escape")
            toggle(false);
    });
}

const search = document.getElementById("search");

if (search) {
    const input = search.querySelector("input");
    const results = document.getElementById("searchResults");
    let timer;
    let lastText = "";

    input.addEventListener("input", () => {
        clearTimeout(timer);
        lastText = input.value.trim();

        if (lastText.length < 2) {
            results.hidden = true;
            return;
        }

        timer = setTimeout(() => loadResults(lastText), 220);
    });

    async function loadResults(text) {
        const response = await fetch("/Anime/Search?search=" + encodeURIComponent(text));
        if (!response.ok || text !== lastText)
            return;

        const animes = await response.json();
        results.replaceChildren();

        for (const anime of animes) {
            const link = document.createElement("a");
            link.href = "/Anime/Details/" + anime.id;
            link.innerHTML = '<img alt="" width="40" height="60" /><span><strong></strong><small></small></span>';
            link.querySelector("img").src = anime.posterUrl;
            link.querySelector("strong").textContent = anime.title;
            link.querySelector("small").textContent = anime.releaseYear;
            results.append(link);
        }

        if (animes.length === 0) {
            const empty = document.createElement("p");
            empty.textContent = "Belə anime tapılmadı";
            results.append(empty);
        }

        results.hidden = false;
    }

    document.addEventListener("click", e => {
        if (!search.contains(e.target))
            results.hidden = true;
    });
    search.addEventListener("keydown", e => {
        if (e.key === "Escape")
            results.hidden = true;
    });
}

document.querySelectorAll(".tabs button").forEach(tab => {
    tab.addEventListener("click", () => {
        tab.parentElement.querySelectorAll("button").forEach(item => {
            const isSelected = item === tab;
            item.setAttribute("aria-selected", isSelected);
            document.getElementById(item.getAttribute("aria-controls")).hidden = !isSelected;
        });
    });
});

const filter = document.getElementById("filter");

if (filter) {
    filter.querySelectorAll("select").forEach(select => select.addEventListener("change", () => filter.requestSubmit()));
    filter.addEventListener("submit", () => {
        filter.querySelectorAll("input, select").forEach(field => field.disabled = !field.value);
    });
}

document.querySelectorAll("[data-favorite]").forEach(button => {
    button.addEventListener("click", async () => {
        button.disabled = true;

        try {
            const response = await post("/Favorite/Toggle/" + button.dataset.favorite);
            if (!response)
                return;

            const data = await response.json();
            button.classList.toggle("is-on", data.isFavorite);
            button.setAttribute("aria-pressed", data.isFavorite);
            button.querySelector("span").textContent = data.isFavorite ? "Siyahımdadır" : "Siyahıma əlavə et";
        } catch (error) {
            showToast(error.message, true);
        }

        button.disabled = false;
    });
});

document.addEventListener("click", e => {
    const card = e.target.closest(".card");

    if (!card || e.ctrlKey || e.metaKey)
        return;

    document.querySelectorAll(".hero-details .hero-poster").forEach(poster => poster.style.viewTransitionName = "none");
    card.querySelector(".card-poster").style.viewTransitionName = "poster";
});

addEventListener("pageshow", e => {
    if (!e.persisted)
        return;

    document.querySelectorAll(".card-poster").forEach(poster => poster.style.viewTransitionName = "");
    if (filter)
        filter.querySelectorAll("input, select").forEach(field => field.disabled = false);
});

document.addEventListener("error", e => {
    if (e.target.tagName === "IMG" && !e.target.src.endsWith("/images/no-image.svg"))
        e.target.src = "/images/no-image.svg";
}, true);

document.querySelectorAll(".slider").forEach(slider => {
    const line = slider.querySelector(".slider-line");
    const buttons = slider.querySelectorAll(".slider-btn");
    let startX = 0, startScroll = 0, isDown = false, isDragged = false;

    function checkButtons() {
        buttons[0].disabled = line.scrollLeft < 8;
        buttons[1].disabled = line.scrollLeft + line.clientWidth > line.scrollWidth - 8;
    }

    buttons.forEach(button => {
        button.addEventListener("click", () => line.scrollBy({ left: button.dataset.slide * line.clientWidth * .8, behavior: "smooth" }));
    });

    line.addEventListener("scroll", checkButtons, { passive: true });
    new ResizeObserver(checkButtons).observe(line);

    line.addEventListener("pointerdown", e => {
        if (e.pointerType !== "mouse" || e.button !== 0)
            return;

        isDown = true;
        isDragged = false;
        startX = e.clientX;
        startScroll = line.scrollLeft;
    });

    addEventListener("pointermove", e => {
        if (!isDown)
            return;

        if (Math.abs(e.clientX - startX) > 6) {
            isDragged = true;
            line.classList.add("is-dragging");
        }

        if (isDragged)
            line.scrollLeft = startScroll - (e.clientX - startX);
    });

    addEventListener("pointerup", () => {
        isDown = false;
        line.classList.remove("is-dragging");
    });

    line.addEventListener("dragstart", e => e.preventDefault());
    line.addEventListener("click", e => {
        if (isDragged) {
            e.preventDefault();
            e.stopPropagation();
            isDragged = false;
        }
    }, true);
});

document.querySelectorAll("[data-trailer]").forEach(button => {
    button.addEventListener("click", () => {
        const dialog = document.createElement("dialog");
        dialog.className = "dialog trailer";
        dialog.innerHTML = '<iframe allow="autoplay; encrypted-media; picture-in-picture; fullscreen" allowfullscreen referrerpolicy="strict-origin-when-cross-origin"></iframe><button type="button" class="icon-btn" aria-label="Bağla"><svg class="icon"><use href="#i-close" /></svg></button>';

        const frame = dialog.querySelector("iframe");
        frame.title = button.dataset.title + " treyleri";
        frame.src = "https://www.youtube-nocookie.com/embed/" + button.dataset.trailer + "?autoplay=1&rel=0";

        dialog.addEventListener("click", e => {
            if (e.target === dialog || e.target.closest("button"))
                dialog.close();
        });
        dialog.addEventListener("close", () => dialog.remove());

        document.body.append(dialog);
        dialog.showModal();
    });
});

document.querySelectorAll("[data-random]").forEach(button => {
    button.addEventListener("click", async () => {
        button.disabled = true;

        try {
            const response = await fetch("/Anime/Random");
            if (!response.ok)
                throw new Error("Anime tapılmadı");

            const anime = await response.json();
            location.href = "/Anime/Details/" + anime.id;
        } catch (error) {
            button.disabled = false;
            showToast(error.message, true);
        }
    });
});

if (matchMedia("(hover: hover)").matches) {
    document.querySelectorAll("a[data-preview]").forEach(link => {
        const box = link.querySelector(".ep-thumb") || link;
        let timer;

        link.addEventListener("pointerenter", () => {
            timer = setTimeout(() => {
                const video = document.createElement("video");
                video.muted = true;
                video.loop = true;
                video.playsInline = true;
                video.src = link.dataset.preview;
                box.append(video);
                video.play().catch(() => video.remove());
            }, 450);
        });

        link.addEventListener("pointerleave", () => {
            clearTimeout(timer);
            box.querySelectorAll("video").forEach(video => {
                video.removeAttribute("src");
                video.load();
                video.remove();
            });
        });
    });
}
