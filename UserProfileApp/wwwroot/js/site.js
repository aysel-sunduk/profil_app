document.addEventListener("DOMContentLoaded", () => {
    const passwordInputs = document.querySelectorAll("[data-password-monitor]");

    passwordInputs.forEach((input) => {
        const checklistId = input.getAttribute("data-checklist-id");
        const checklist = checklistId ? document.getElementById(checklistId) : null;
        if (!checklist) {
            return;
        }

        const items = {
            length: checklist.querySelector('[data-rule="length"]'),
            uppercase: checklist.querySelector('[data-rule="uppercase"]'),
            digit: checklist.querySelector('[data-rule="digit"]'),
            special: checklist.querySelector('[data-rule="special"]')
        };

        const updateChecklist = () => {
            const value = input.value ?? "";
            const rules = {
                length: value.length >= 6,
                uppercase: /[A-Z]/.test(value),
                digit: /\d/.test(value),
                special: /[^A-Za-z0-9]/.test(value)
            };

            Object.entries(rules).forEach(([rule, met]) => {
                const item = items[rule];
                if (!item) {
                    return;
                }

                item.classList.toggle("met", met);
                const indicator = item.querySelector(".indicator");
                if (indicator) {
                    indicator.textContent = met ? "✓" : "";
                }
            });
        };

        input.addEventListener("input", updateChecklist);
        updateChecklist();
    });
});
