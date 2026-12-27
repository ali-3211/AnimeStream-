const csrfToken = document.querySelector("meta[name=csrf-token]").content;
const reducedMotion = matchMedia("(prefers-reduced-motion: reduce)").matches;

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

const hero = document.getElementById("hero");

if (hero) {
    const slides = [...hero.querySelectorAll(".hero-slide")];
    const picks = [...hero.querySelectorAll(".hero-pick")];
    let current = 0;

    function openSlide(index, x, y) {
        const oldSlide = slides[current];
        const newSlide = slides[index];

        slides.forEach(slide => slide.classList.remove("is-leaving", "is-entering"));

        if (oldSlide !== newSlide) {
            oldSlide.classList.replace("is-active", "is-leaving");
            oldSlide.setAttribute("aria-hidden", "true");
        }

        newSlide.style.setProperty("--x", x);
        newSlide.style.setProperty("--y", y);
        newSlide.setAttribute("aria-hidden", "false");
        void newSlide.offsetWidth;
        newSlide.classList.add("is-active", "is-entering");

        picks.forEach((pick, i) => pick.classList.toggle("is-active", i === index));
        current = index;
    }

    function openFromPick(index) {
        const heroBox = hero.getBoundingClientRect();
        const pickBox = picks[index].getBoundingClientRect();
        openSlide(index, pickBox.left - heroBox.left + pickBox.width / 2 + "px", pickBox.top - heroBox.top + pickBox.height / 2 + "px");
    }

    picks.forEach((pick, i) => {
        pick.addEventListener("click", () => {
            if (i !== current)
                openFromPick(i);
        });
        pick.querySelector(".hero-timer").addEventListener("animationend", () => {
            if (!reducedMotion && slides.length > 1)
                openFromPick((current + 1) % slides.length);
        });
    });

    hero.addEventListener("mouseenter", () => hero.classList.add("is-paused"));
    hero.addEventListener("mouseleave", () => {
        hero.classList.remove("is-paused");
        hero.style.setProperty("--mx", 0);
        hero.style.setProperty("--my", 0);
    });
    hero.addEventListener("focusin", () => hero.classList.add("is-paused"));
    hero.addEventListener("focusout", () => hero.classList.remove("is-paused"));

    if (!reducedMotion && matchMedia("(hover: hover)").matches) {
        hero.addEventListener("mousemove", e => {
            hero.style.setProperty("--mx", (e.clientX / innerWidth - .5) * 2);
            hero.style.setProperty("--my", (e.clientY / innerHeight - .5) * 2);
        });
    }

    if (!sessionStorage.getItem("introShown")) {
        sessionStorage.setItem("introShown", "1");
        slides[0].classList.add("is-entering");
    }
}

const topBox = document.getElementById("top");

if (topBox) {
    const images = [...topBox.querySelectorAll(".top-screen img")];
    const items = [...topBox.querySelectorAll(".top-item")];
    const screen = topBox.querySelector(".top-screen");
    let current = 0;

    function openImage(index) {
        if (index === current)
            return;

        const itemBox = items[index].getBoundingClientRect();
        const screenBox = screen.getBoundingClientRect();

        images.forEach(image => image.classList.remove("is-old", "is-opening"));
        images[current].classList.replace("is-active", "is-old");
        images[index].style.setProperty("--x", "100%");
        images[index].style.setProperty("--y", itemBox.top - screenBox.top + itemBox.height / 2 + "px");
        images[index].classList.add("is-active", "is-opening");

        items[current].classList.remove("is-active");
        items[index].classList.add("is-active");
        current = index;
    }

    items.forEach((item, i) => {
        item.addEventListener("mouseenter", () => openImage(i));
        item.addEventListener("focus", () => openImage(i));
    });
}

const deal = document.querySelector(".deal");

if (deal && !reducedMotion && deal.getBoundingClientRect().top > innerHeight) {
    deal.classList.add("is-waiting");

    [...deal.children].forEach((card, i) => {
        card.style.setProperty("--dx", 120 - (i % 6) * 60 + "px");
        card.style.setProperty("--delay", i * .05 + "s");
    });

    const observer = new IntersectionObserver(entries => {
        if (!entries[0].isIntersecting)
            return;

        deal.classList.remove("is-waiting");
        observer.disconnect();
        setTimeout(() => [...deal.children].forEach(card => card.style.removeProperty("--delay")), 1500);
    }, { threshold: .1 });

    observer.observe(deal);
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
    const oldPoster = document.querySelector(".details-poster");

    if (!card)
        return;

    if (oldPoster)
        oldPoster.style.viewTransitionName = "none";

    card.querySelector(".card-poster").style.viewTransitionName = "poster";
});

addEventListener("pageshow", e => {
    if (!e.persisted)
        return;

    document.querySelectorAll(".card-poster").forEach(poster => poster.style.viewTransitionName = "");
    if (filter)
        filter.querySelectorAll("input, select").forEach(field => field.disabled = false);
});
