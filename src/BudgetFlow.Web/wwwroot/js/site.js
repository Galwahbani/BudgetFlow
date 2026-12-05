// BudgetFlow — Theme management

(() => {
    const storageKey = "budgetflow-theme";
    const root = document.documentElement;

    const systemTheme = window.matchMedia(
        "(prefers-color-scheme: dark)"
    );

    let preference = null;

    try {
        const saved = localStorage.getItem(storageKey);

        if (saved === "light" || saved === "dark") {
            preference = saved;
        }
    } catch {
        // Use the system preference when storage is unavailable.
    }

    function applyTheme() {
        const theme = preference ||
            (systemTheme.matches ? "dark" : "light");

        root.setAttribute("data-bs-theme", theme);

        const button = document.getElementById("bf-theme-toggle");

        if (button) {
            button.setAttribute(
                "aria-checked",
                String(theme === "dark")
            );
        }
    }

    applyTheme();

    document.addEventListener("DOMContentLoaded", () => {
        applyTheme();

        const button = document.getElementById("bf-theme-toggle");

        button?.addEventListener("click", () => {
            preference = root.getAttribute("data-bs-theme") === "dark"
                ? "light"
                : "dark";

            try {
                localStorage.setItem(storageKey, preference);
            } catch {
                // The selected theme remains active for this page.
            }

            applyTheme();
        });
    });

    systemTheme.addEventListener("change", () => {
        if (!preference) {
            applyTheme();
        }
    });
})();


/* BudgetFlow — Shared icon tooltips */

document.addEventListener("DOMContentLoaded", () => {
    if (!window.bootstrap?.Tooltip)
        return;

    const selector = [
        "button[aria-label]",
        "a[aria-label]",
        "button[data-tooltip]",
        "a[data-tooltip]",
        ".bf-date-trigger input"
    ].join(",");

    const tooltips = [];

    document.querySelectorAll(selector).forEach(element => {

        const label =
            element.getAttribute("data-tooltip")
            || element.getAttribute("aria-label")
            || element.getAttribute("title");

        if (!label)
            return;

        // Only enhance icon-only controls.
        if (element.textContent.trim()
            && !element.hasAttribute("data-tooltip"))
            return;

        if (!element.hasAttribute("aria-label")) {
            element.setAttribute("aria-label", label);
        }

        element.removeAttribute("title");

        const tooltip =
            bootstrap.Tooltip.getOrCreateInstance(element, {
                title: label,
                trigger: "hover focus",
                placement: "bottom",
                fallbackPlacements: ["top", "left", "right"],
                container: "body",
                boundary: document.body,
                customClass: "bf-tooltip",
                html: false,
                animation:
                    !element.matches(".bf-date-trigger input")
                    && !window.matchMedia(
                        "(prefers-reduced-motion: reduce)"
                    ).matches,
                delay: {
                    show: 300,
                    hide: 0
                }
            });

        tooltips.push(tooltip);

        if (element.matches(".bf-date-trigger input")) {

            const dismissTooltip = () => {
                tooltip.disable();
                tooltip.hide();
            };

            element.addEventListener("pointerdown", dismissTooltip);
            element.addEventListener("click", dismissTooltip);
            element.addEventListener("change", dismissTooltip);

            element.addEventListener("pointerenter", () => {
                tooltip.enable();
            });

            element.addEventListener("focus", () => {
                tooltip.enable();
            });

        } else {
            element.addEventListener("click", () => {
                tooltip.hide();
            });
        }
    });

    document.addEventListener("keydown", event => {
        if (event.key === "Escape") {
            tooltips.forEach(tooltip => tooltip.hide());
        }
    });
});
