// Restore the tab preference before the first financial value is rendered.
(() => {
    "use strict";

    const dashboard = document.currentScript.closest(".bf-dashboard");
    const button = dashboard.querySelector(".bf-privacy-toggle");
    const key = "budgetflow-dashboard-private";

    function apply(masked) {
        dashboard.classList.toggle("bf-private", masked);
        button.setAttribute("aria-pressed", String(masked));
    }

    function restore() {
        try {
            apply(sessionStorage.getItem(key) === "1");
        } catch {
            // The toggle still works on this page when storage is disabled.
        }
    }

    restore();
    button.hidden = false;
    button.addEventListener("click", () => {
        const masked = !dashboard.classList.contains("bf-private");
        apply(masked);
        try {
            if (masked) sessionStorage.setItem(key, "1");
            else sessionStorage.removeItem(key);
        } catch {
            // Do not fall back to persistent storage.
        }
    });

    window.addEventListener("pageshow", event => {
        if (event.persisted) restore();
    });
})();
