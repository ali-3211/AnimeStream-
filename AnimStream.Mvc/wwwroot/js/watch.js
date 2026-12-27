function formatTime(value) {
    const seconds = Math.floor(value || 0);
    const h = Math.floor(seconds / 3600);
    const m = Math.floor(seconds % 3600 / 60);
    const s = String(seconds % 60).padStart(2, "0");
    return h > 0 ? h + ":" + String(m).padStart(2, "0") + ":" + s : m + ":" + s;
}

function setIcon(button, name) {
    button.querySelector("use").setAttribute("href", "#i-" + name);
}

const player = document.getElementById("player");

if (player) {
    const video = player.querySelector("video");
    const episodeId = player.dataset.id;
    const startPosition = Number(player.dataset.position);
    const seek = player.querySelector(".player-seek input");
    const played = player.querySelector(".player-played");
    const buffer = player.querySelector(".player-buffer");
    const tip = player.querySelector(".player-tip");
    const loader = player.querySelector(".player-loader");
    const resume = player.querySelector(".player-resume");
    const nextBox = player.querySelector(".player-next");
    const volume = player.querySelector(".player-volume");
    const playBtn = player.querySelector("[data-action=play]");
    const muteBtn = player.querySelector("[data-action=mute]");
    const speedBtn = player.querySelector("[data-action=speed]");
    const speeds = [1, 1.25, 1.5, 2, 0.75];

    let idleTimer;
    let nextTimer;
    let isViewed = false;
    let watchedSeconds = 0;
    let lastTime = 0;
    let lastSaved = 0;

    function togglePlay() {
        if (video.paused)
            video.play().catch(() => { });
        else
            video.pause();
    }

    function wake() {
        player.classList.remove("is-idle");
        clearTimeout(idleTimer);

        if (!video.paused)
            idleTimer = setTimeout(() => player.classList.add("is-idle"), 2600);
    }

    function goTo(time) {
        video.currentTime = Math.max(0, Math.min(video.duration || 0, time));
        drawTime();
    }

    function drawTime() {
        const percent = video.duration ? video.currentTime / video.duration : 0;
        played.style.width = percent * 100 + "%";
        seek.value = Math.round(percent * 1000);
        seek.setAttribute("aria-valuetext", formatTime(video.currentTime));
        player.querySelector("[data-current]").textContent = formatTime(video.currentTime);
    }

    function setVolume(value) {
        video.volume = Math.max(0, Math.min(1, value));
        video.muted = video.volume === 0;
        localStorage.setItem("volume", video.volume);
    }

    function toggleFull() {
        if (document.fullscreenElement)
            document.exitFullscreen();
        else if (player.requestFullscreen)
            player.requestFullscreen();
        else if (video.webkitEnterFullscreen)
            video.webkitEnterFullscreen();
    }

    function saveProgress() {
        if (!player.dataset.logged || !video.duration || video.currentTime < 1)
            return;

        lastSaved = video.currentTime;
        fetch("/Watch/Progress/" + episodeId, {
            method: "POST",
            keepalive: true,
            headers: { "RequestVerificationToken": csrfToken, "X-Requested-With": "XMLHttpRequest" },
            body: new URLSearchParams({ position: Math.floor(video.currentTime), duration: Math.floor(video.duration) })
        }).catch(() => { });
    }

    function showNext() {
        if (!nextBox)
            return;

        const count = nextBox.querySelector("[data-count]");
        let seconds = 8;
        count.textContent = seconds;
        nextBox.hidden = false;
        clearInterval(nextTimer);

        nextTimer = setInterval(() => {
            seconds--;
            count.textContent = seconds;

            if (seconds <= 0) {
                clearInterval(nextTimer);
                location.href = player.dataset.next;
            }
        }, 1000);
    }

    function hideNext() {
        clearInterval(nextTimer);
        if (nextBox)
            nextBox.hidden = true;
    }

    function loadInfo() {
        player.querySelector("[data-duration]").textContent = formatTime(video.duration);

        if (startPosition > 5 && startPosition < video.duration - 3)
            goTo(startPosition);
        else if (resume)
            resume.hidden = true;

        lastTime = video.currentTime;
    }

    if (video.readyState > 0)
        loadInfo();
    else
        video.addEventListener("loadedmetadata", loadInfo, { once: true });

    video.addEventListener("play", () => {
        player.classList.add("is-started");
        setIcon(playBtn, "pause");
        playBtn.setAttribute("aria-label", "Dayandır");
        hideNext();
        wake();
    });

    video.addEventListener("pause", () => {
        setIcon(playBtn, "play");
        playBtn.setAttribute("aria-label", "Oynat");
        wake();
        saveProgress();
    });

    video.addEventListener("timeupdate", () => {
        const step = video.currentTime - lastTime;
        lastTime = video.currentTime;

        if (step > 0 && step < 2)
            watchedSeconds += step;

        if (!isViewed && watchedSeconds > 5) {
            isViewed = true;
            post("/Watch/AddView/" + episodeId).catch(() => { });
        }

        if (Math.abs(video.currentTime - lastSaved) > 10)
            saveProgress();

        drawTime();
    });

    video.addEventListener("progress", () => {
        if (video.buffered.length > 0 && video.duration)
            buffer.style.transform = "scaleX(" + video.buffered.end(video.buffered.length - 1) / video.duration + ")";
    });

    video.addEventListener("volumechange", () => {
        volume.value = video.muted ? 0 : video.volume;
        setIcon(muteBtn, video.muted ? "mute" : "volume");
        muteBtn.setAttribute("aria-label", video.muted ? "Səsi aç" : "Səsi bağla");
    });

    video.addEventListener("waiting", () => loader.hidden = false);
    video.addEventListener("playing", () => loader.hidden = true);
    video.addEventListener("canplay", () => loader.hidden = true);
    video.addEventListener("ended", showNext);
    video.addEventListener("error", () => player.querySelector(".player-error").hidden = false);
    video.addEventListener("click", togglePlay);
    video.addEventListener("dblclick", toggleFull);

    player.querySelector(".player-big").addEventListener("click", togglePlay);
    player.addEventListener("mousemove", wake);
    player.addEventListener("touchstart", wake, { passive: true });
    addEventListener("pagehide", saveProgress);

    seek.addEventListener("input", () => {
        hideNext();
        goTo(seek.value / 1000 * video.duration);
    });

    seek.addEventListener("mousemove", e => {
        const box = seek.getBoundingClientRect();
        const percent = Math.max(0, Math.min(1, (e.clientX - box.left) / box.width));
        tip.hidden = false;
        tip.style.left = percent * 100 + "%";
        tip.textContent = formatTime(percent * video.duration);
    });
    seek.addEventListener("mouseleave", () => tip.hidden = true);

    volume.addEventListener("input", () => setVolume(Number(volume.value)));

    player.querySelector(".player-buttons").addEventListener("click", e => {
        const button = e.target.closest("[data-action]");
        if (!button)
            return;

        switch (button.dataset.action) {
            case "play":
                togglePlay();
                break;
            case "mute":
                if (video.muted && video.volume === 0)
                    setVolume(.5);
                else
                    video.muted = !video.muted;
                break;
            case "speed":
                video.playbackRate = speeds[(speeds.indexOf(video.playbackRate) + 1) % speeds.length];
                speedBtn.textContent = video.playbackRate + "x";
                break;
            case "pip":
                if (document.pictureInPictureElement)
                    document.exitPictureInPicture();
                else
                    video.requestPictureInPicture().catch(() => showToast("Kiçik pəncərə açılmadı", true));
                break;
            case "full":
                toggleFull();
                break;
        }
    });

    if (!document.pictureInPictureEnabled)
        player.querySelector("[data-action=pip]").hidden = true;

    if (resume) {
        resume.querySelector("button").addEventListener("click", () => {
            goTo(0);
            resume.hidden = true;
        });
        setTimeout(() => resume.hidden = true, 12000);
    }

    if (nextBox)
        nextBox.querySelector("[data-cancel]").addEventListener("click", hideNext);

    document.addEventListener("keydown", e => {
        if (e.ctrlKey || e.altKey || e.metaKey || e.target.closest("input, textarea, select, dialog"))
            return;

        const key = e.key.toLowerCase();

        if (key === " " && e.target.closest("button, a, summary"))
            return;

        if (key === " " || key === "k")
            togglePlay();
        else if (key === "arrowleft")
            goTo(video.currentTime - 5);
        else if (key === "arrowright")
            goTo(video.currentTime + 5);
        else if (key === "f")
            toggleFull();
        else if (key === "m")
            video.muted = !video.muted;
        else
            return;

        e.preventDefault();
        wake();
    });

    const savedVolume = localStorage.getItem("volume");
    if (savedVolume !== null)
        setVolume(Number(savedVolume));
}

document.querySelectorAll("[data-like]").forEach(button => {
    button.addEventListener("click", async () => {
        button.disabled = true;

        try {
            const response = await post("/Watch/Like/" + button.dataset.like);
            if (!response)
                return;

            const data = await response.json();
            button.classList.toggle("is-on", data.isLiked);
            button.classList.toggle("is-bursting", data.isLiked);
            button.setAttribute("aria-pressed", data.isLiked);
            button.querySelector("[data-count]").textContent = data.count;
        } catch (error) {
            showToast(error.message, true);
        }

        button.disabled = false;
    });
});

const comments = document.getElementById("comments");
const commentList = document.getElementById("commentList");
const commentForm = document.getElementById("commentForm");

function updateCommentCount() {
    const count = commentList.querySelectorAll(".comment").length;
    document.getElementById("commentCount").textContent = count;
    document.getElementById("commentEmpty").hidden = count > 0;
}

async function sendComment(form, parentId) {
    const text = form.querySelector("textarea");
    const button = form.querySelector("[type=submit]");
    const data = { EpisodeId: comments.dataset.episode, Content: text.value };

    if (parentId)
        data.ParentCommentId = parentId;

    button.disabled = true;

    try {
        const response = await post("/Comment/Create", data);
        if (!response)
            return null;

        const box = document.createElement("template");
        box.innerHTML = (await response.text()).trim();
        text.value = "";
        return box.content.firstElementChild;
    } catch (error) {
        showToast(error.message, true);
        return null;
    } finally {
        button.disabled = false;
    }
}

if (commentForm) {
    commentForm.addEventListener("submit", async e => {
        e.preventDefault();
        const comment = await sendComment(commentForm);

        if (comment) {
            comment.classList.add("is-new");
            commentList.prepend(comment);
            updateCommentCount();
        }
    });
}

commentList.addEventListener("click", async e => {
    const replyBtn = e.target.closest("[data-reply]");
    const deleteBtn = e.target.closest("[data-delete]");

    if (replyBtn)
        openReply(replyBtn);

    if (deleteBtn && await askConfirm("Şərh silinsin?")) {
        try {
            await post("/Comment/Delete/" + deleteBtn.dataset.delete);
            deleteBtn.closest(".comment").remove();
            updateCommentCount();
        } catch (error) {
            showToast(error.message, true);
        }
    }
});

function openReply(button) {
    const oldForm = commentList.querySelector(".reply-form");
    if (oldForm)
        oldForm.remove();

    const comment = button.closest(".comment");
    const parent = comment.closest(".replies") ? comment.closest(".replies").closest(".comment") : comment;
    const form = document.getElementById("replyTemplate").content.firstElementChild.cloneNode(true);
    const text = form.querySelector("textarea");

    button.closest(".comment-actions").after(form);

    if (parent !== comment)
        text.value = "@" + button.dataset.user + " ";

    text.focus();

    form.querySelector("[data-cancel]").addEventListener("click", () => form.remove());
    form.addEventListener("submit", async e => {
        e.preventDefault();
        const reply = await sendComment(form, button.dataset.reply);

        if (reply) {
            reply.classList.add("is-new");
            parent.querySelector(".replies").append(reply);
            form.remove();
            updateCommentCount();
        }
    });
}
