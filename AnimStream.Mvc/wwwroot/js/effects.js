const reducedMotion = matchMedia("(prefers-reduced-motion: reduce)").matches;
const hasMouse = matchMedia("(hover: hover) and (pointer: fine)").matches;

const fxCanvas = document.getElementById("fx");
const fxContext = fxCanvas.getContext("2d");
let fxItems = [];
let fxRunning = false;

function resizeFx() {
    const ratio = Math.min(devicePixelRatio, 2);
    fxCanvas.width = innerWidth * ratio;
    fxCanvas.height = innerHeight * ratio;
    fxContext.setTransform(ratio, 0, 0, ratio, 0, 0);
}

function getColor(element, name) {
    return getComputedStyle(element).getPropertyValue(name).trim() || "#e11d2a";
}

function runFx() {
    const now = performance.now();
    fxContext.clearRect(0, 0, innerWidth, innerHeight);
    fxItems = fxItems.filter(item => now - item.start < item.time);

    for (const item of fxItems)
        item.draw((now - item.start) / item.time);

    if (fxItems.length > 0)
        requestAnimationFrame(runFx);
    else
        fxRunning = false;
}

function burst(x, y, color, size, count) {
    if (reducedMotion)
        return;

    const lines = Array.from({ length: count }, (_, i) => ({
        angle: Math.PI * 2 * i / count + Math.random() * .3,
        length: size * (.6 + Math.random() * .7),
        width: 2 + Math.random() * size * .03
    }));

    const draw = t => {
        const out = 1 - Math.pow(1 - t, 3);
        fxContext.fillStyle = color;

        for (const line of lines) {
            const from = line.length * out * .55 + size * .15;
            const to = line.length * (.4 + out * .9);
            const side = line.width * (1 - t);
            const cos = Math.cos(line.angle);
            const sin = Math.sin(line.angle);

            fxContext.beginPath();
            fxContext.moveTo(x + cos * from - sin * side, y + sin * from + cos * side);
            fxContext.lineTo(x + cos * to, y + sin * to);
            fxContext.lineTo(x + cos * from + sin * side, y + sin * from - cos * side);
            fxContext.fill();
        }
    };

    fxItems.push({ start: performance.now(), time: 520, draw });

    if (!fxRunning) {
        fxRunning = true;
        requestAnimationFrame(runFx);
    }
}

function startParticles(canvas) {
    if (reducedMotion)
        return { setColor() { } };

    const context = canvas.getContext("2d");
    let items = [];
    let color = "#ffffff";
    let isVisible = true;
    let last = performance.now();

    function resize() {
        canvas.width = canvas.clientWidth;
        canvas.height = canvas.clientHeight;
        items = Array.from({ length: Math.round(canvas.width / 28) }, () => ({
            x: Math.random() * canvas.width,
            y: Math.random() * canvas.height,
            z: .3 + Math.random(),
            wave: Math.random() * 6
        }));
    }

    function run(now) {
        const step = Math.min(.05, (now - last) / 1000);
        last = now;

        if (isVisible && !document.hidden) {
            context.clearRect(0, 0, canvas.width, canvas.height);
            context.fillStyle = color;

            for (const item of items) {
                item.x += Math.sin(now / 900 + item.wave) * 16 * step;
                item.y -= 34 * item.z * step;

                if (item.y < -10) {
                    item.y = canvas.height + 10;
                    item.x = Math.random() * canvas.width;
                }

                context.globalAlpha = Math.max(0, .35 + .5 * Math.sin(now / 420 + item.wave)) * Math.min(1, item.z);
                context.beginPath();
                context.arc(item.x, item.y, item.z * 1.9, 0, 7);
                context.fill();
            }
        }

        requestAnimationFrame(run);
    }

    new ResizeObserver(resize).observe(canvas);
    new IntersectionObserver(entries => isVisible = entries[0].isIntersecting).observe(canvas);
    resize();
    requestAnimationFrame(run);

    return {
        setColor(value) {
            color = value;
        }
    };
}

function followPointer(area, onMove) {
    if (reducedMotion || !hasMouse)
        return;

    let targetX = 0, targetY = 0, x = 0, y = 0, isRunning = false;

    function run() {
        x += (targetX - x) * .12;
        y += (targetY - y) * .12;
        onMove(x, y);

        if (Math.abs(targetX - x) + Math.abs(targetY - y) > .002)
            requestAnimationFrame(run);
        else
            isRunning = false;
    }

    function start() {
        if (!isRunning) {
            isRunning = true;
            requestAnimationFrame(run);
        }
    }

    area.addEventListener("pointermove", e => {
        const box = area.getBoundingClientRect();
        targetX = (e.clientX - box.left) / box.width * 2 - 1;
        targetY = (e.clientY - box.top) / box.height * 2 - 1;
        start();
    });
    area.addEventListener("pointerleave", () => {
        targetX = targetY = 0;
        start();
    });
}

function tiltCard(card) {
    const box = card.querySelector(".card-3d");

    followPointer(card, (x, y) => {
        box.style.setProperty("--rx", (-y * 9).toFixed(2) + "deg");
        box.style.setProperty("--ry", (x * 12).toFixed(2) + "deg");
        box.style.setProperty("--px", ((x + 1) * 50).toFixed(1) + "%");
        box.style.setProperty("--py", ((y + 1) * 50).toFixed(1) + "%");
    });
}

addEventListener("resize", resizeFx);
resizeFx();

document.querySelectorAll("[data-tilt]").forEach(tiltCard);

const wall = document.querySelector(".wall");

if (wall) {
    followPointer(document.querySelector(".auth"), (x, y) => {
        wall.style.setProperty("--mx", x.toFixed(3));
        wall.style.setProperty("--my", y.toFixed(3));
    });
}

const revealItems = document.querySelectorAll("[data-reveal]");

if (revealItems.length > 0 && !reducedMotion) {
    const observer = new IntersectionObserver(entries => {
        entries.filter(x => x.isIntersecting).forEach(x => {
            x.target.classList.replace("is-hidden", "is-shown");
            observer.unobserve(x.target);
        });
    }, { threshold: .15 });

    revealItems.forEach(item => {
        if (item.getBoundingClientRect().top > innerHeight * .9) {
            item.classList.add("is-hidden");
            observer.observe(item);
        }
    });
}
