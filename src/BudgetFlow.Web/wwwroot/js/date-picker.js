(() => {
    "use strict";

    document.querySelectorAll('input[data-bf-date]')
        .forEach(field => {

            const initialValue = field.value;
            const label = field.labels?.[0]?.textContent.trim()
                || "Datum";

            const toGerman = value =>
                /^\d{4}-\d{2}-\d{2}$/.test(value)
                    ? value.split("-").reverse().join(".")
                    : value;

            const toIso = value => {
                const match = value.trim().match(
                    /^(\d{2})\.(\d{2})\.(\d{4})$/
                );

                return match
                    ? `${match[3]}-${match[2]}-${match[1]}`
                    : "";
            };

            const wrapper = document.createElement("div");
            wrapper.className = "bf-date-field";

            field.before(wrapper);
            wrapper.append(field);

            field.value = toGerman(initialValue);
            field.placeholder = "Datum wählen";
            field.title = "Datum im Format TT.MM.JJJJ";
            field.maxLength = 10;
            field.autocomplete = "off";

            const trigger = document.createElement("span");
            trigger.className = "bf-date-trigger";

            trigger.innerHTML = `
                <svg class="bf-icon" viewBox="0 0 24 24"
                     aria-hidden="true">
                    <rect x="3" y="5" width="18" height="16" rx="3"/>
                    <path d="M7 3v4M17 3v4M3 10h18"/>
                </svg>`;

            const picker = document.createElement("input");

            picker.type = "date";
            picker.value = toIso(field.value);
            picker.lang = "de-DE";
            picker.setAttribute("aria-label", label + " – Kalender");

            trigger.append(picker);
            wrapper.append(trigger);

            field.addEventListener("input", () => {
                picker.value = toIso(field.value);
            });

            picker.addEventListener("change", () => {
                field.value = toGerman(picker.value);

                // Dismiss the native calendar after selection.
                picker.blur();
            });

            picker.addEventListener("click", () => {
                try {
                    picker.showPicker?.();
                } catch {
                    // Retain the browser's native interaction.
                }
            });
        });
})();
