const premium = document.getElementById("premium");
const days = document.getElementById("passDays");

premium.querySelectorAll("input[name=planId]").forEach(input => {
    const choose = () => {
        premium.style.setProperty("--metal", input.dataset.metal);
        days.textContent = input.dataset.days + " gün";
        days.classList.remove("is-new");
        void days.offsetWidth;
        days.classList.add("is-new");
    };

    input.addEventListener("change", () => {
        choose();
        const box = premium.querySelector(".pass").getBoundingClientRect();
        burst(box.left + box.width / 2, box.top + box.height / 2, input.dataset.metal, 320, 26);
    });

    if (input.checked)
        choose();
});
