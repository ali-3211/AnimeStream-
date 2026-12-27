const hero = document.getElementById("hero");

if (hero) {
    const slides = [...hero.querySelectorAll(".hero-slide")];
    const dots = [...hero.querySelectorAll(".hero-dots button")];
    const air = startParticles(document.getElementById("heroAir"));
    let current = 0;
    let startX = null;

    function openSlide(index) {
        const next = (index + slides.length) % slides.length;

        slides[current].classList.remove("is-active");
        slides[current].inert = true;
        dots[current].classList.remove("is-active");

        slides[next].classList.add("is-active");
        slides[next].inert = false;
        dots[next].classList.add("is-active");

        current = next;
        air.setColor(getColor(slides[next], "--glow"));
    }

    dots.forEach((dot, i) => {
        dot.addEventListener("click", () => {
            if (i !== current)
                openSlide(i);
        });
        dot.querySelector("i").addEventListener("animationend", () => {
            if (!reducedMotion && slides.length > 1)
                openSlide(current + 1);
        });
    });

    hero.querySelectorAll("[data-hero]").forEach(button => {
        button.addEventListener("click", () => openSlide(current + Number(button.dataset.hero)));
    });

    hero.addEventListener("pointerenter", () => hero.classList.add("is-paused"));
    hero.addEventListener("pointerleave", () => hero.classList.remove("is-paused"));
    hero.addEventListener("focusin", () => hero.classList.add("is-paused"));
    hero.addEventListener("focusout", () => hero.classList.remove("is-paused"));

    hero.addEventListener("touchstart", e => startX = e.touches[0].clientX, { passive: true });
    hero.addEventListener("touchend", e => {
        const move = e.changedTouches[0].clientX - startX;
        if (Math.abs(move) > 50)
            openSlide(current + (move < 0 ? 1 : -1));
        hero.classList.remove("is-paused");
    });

    air.setColor(getColor(slides[0], "--glow"));
}

const gacha = document.getElementById("gacha");

if (gacha) {
    const cards = [...gacha.querySelectorAll(".gacha-card")];
    const result = document.getElementById("gachaResult");
    const watchLink = result.querySelector("[data-watch]");
    let lastId = "";
    let isBusy = false;

    async function pull(card) {
        if (isBusy)
            return;

        isBusy = true;
        card.classList.add("is-shaking");

        try {
            const [response] = await Promise.all([
                fetch("/Anime/Random?exceptId=" + lastId),
                new Promise(resolve => setTimeout(resolve, reducedMotion ? 0 : 900))
            ]);

            if (!response.ok)
                throw new Error("Kart çəkilmədi, yenidən yoxla");

            showCard(card, await response.json());
        } catch (error) {
            showToast(error.message, true);
        }

        card.classList.remove("is-shaking");
        isBusy = false;
    }

    function showCard(card, anime) {
        lastId = anime.id;

        const image = document.createElement("img");
        image.src = anime.posterUrl;
        image.alt = "";
        card.querySelector(".gacha-front").replaceChildren(image);

        gacha.style.setProperty("--glow", anime.color);
        gacha.classList.add("is-open");
        card.classList.add("is-picked");
        cards.forEach(item => item.disabled = true);

        const box = card.getBoundingClientRect();
        burst(box.left + box.width / 2, box.top + box.height / 2, anime.color, 380, 40);
        burst(box.left + box.width / 2, box.top + box.height / 2, "#ffffff", 240, 24);

        result.querySelector("h3").textContent = anime.title;
        result.querySelector("p").textContent = anime.description;
        watchLink.href = "/Watch/Index/" + anime.firstEpisodeId;
        result.hidden = false;
        setTimeout(() => result.scrollIntoView({ block: "nearest", behavior: "smooth" }), 650);
    }

    cards.forEach(card => {
        card.addEventListener("click", () => pull(card));
        tiltCard(card);
    });

    gacha.querySelector("[data-again]").addEventListener("click", () => {
        gacha.classList.remove("is-open");
        result.hidden = true;
        cards.forEach(card => {
            card.disabled = false;
            card.classList.remove("is-picked");
        });
        cards[0].focus({ preventScroll: true });
    });
}
