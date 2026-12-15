// BudgetFlow — Monthly dashboard chart

(() => {
    "use strict";

    const canvas =
        document.getElementById("bf-dashboard-chart");

    const dataElement =
        document.getElementById("bf-dashboard-data");

    if (!canvas || !dataElement)
        return;

    function showFallback() {
        document.getElementById("bf-dashboard-chart-wrap")
            ?.setAttribute("hidden", "");

        document.getElementById("bf-dashboard-chart-error")
            ?.removeAttribute("hidden");

        document.getElementById("bf-expense-grid")
            ?.classList.add("bf-chart-unavailable");
    }

    if (typeof Chart === "undefined") {
        showFallback();
        return;
    }

    const data = JSON.parse(dataElement.textContent);

    if (data.expenses <= 0) {
        showFallback();
        return;
    }

    const currency = new Intl.NumberFormat((document.documentElement.lang === "de-DE" ? "de-DE" : "en-GB"), {
        style: "currency",
        currency: "EUR"
    });

    const percent = new Intl.NumberFormat((document.documentElement.lang === "de-DE" ? "de-DE" : "en-GB"), {
        style: "percent",
        minimumFractionDigits: 1,
        maximumFractionDigits: 1
    });

    const reducedMotion = window.matchMedia(
        "(prefers-reduced-motion: reduce)"
    );

    const root = document.documentElement;

    function surfaceColor() {
        return getComputedStyle(root)
            .getPropertyValue("--bf-surface").trim();
    }

    function categoryColors() {
        return Array.from(
            document.querySelectorAll(".bf-category-row"),
            row => getComputedStyle(row)
                .getPropertyValue("--bf-category-color").trim()
        );
    }

    let chart;

    try {
        chart = new Chart(canvas, {
            type: "doughnut",

            data: {
                labels: data.categories.map(c => c.name),

                datasets: [{
                    data: data.categories.map(c => c.amount),
                    backgroundColor: categoryColors(),
                    borderColor: surfaceColor(),
                    borderWidth: 3,
                    hoverOffset: 8
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: "72%",

                animation: reducedMotion.matches
                    ? false
                    : {
                        duration: 850,
                        easing: "easeOutQuart"
                    },

                plugins: {
                    legend: {
                        display: false
                    },

                    tooltip: {
                        callbacks: {
                            label: context =>
                                currency.format(context.raw),

                            afterLabel: context =>
                                dataElement.dataset.share + ": " +
                                percent.format(
                                    context.raw / data.expenses
                                )
                        }
                    }
                }
            }
        });
    } catch (error) {
        console.error("Dashboard chart:", error);
        showFallback();
        return;
    }

    // Keep chart colors synchronized with light/dark mode.
    new MutationObserver(() => {
        chart.data.datasets[0].borderColor = surfaceColor();
        chart.data.datasets[0].backgroundColor = categoryColors();
        chart.update("none");
    }).observe(root, {
        attributes: true,
        attributeFilter: ["data-bs-theme"]
    });
})();


// Ocean Blue 2.0 — Financial figures

(() => {
    "use strict";

    if (window.matchMedia(
        "(prefers-reduced-motion: reduce)"
    ).matches) return;

    if (document.visibilityState !== "visible") return;

    const currency = new Intl.NumberFormat((document.documentElement.lang === "de-DE" ? "de-DE" : "en-GB"), {
        style: "currency",
        currency: "EUR"
    });

    document.querySelectorAll("[data-bf-count]")
        .forEach(element => {

            const amount = Number(element.dataset.bfCount);
            const cents = Math.round(amount * 100);

            if (!Number.isSafeInteger(cents) || cents === 0)
                return;

            const finalText = element.textContent.trim();
            const start = performance.now();
            const duration = 550;

            function animate(now) {
                const progress = Math.min(
                    1, (now - start) / duration
                );

                const eased = 1 - Math.pow(1 - progress, 3);

                const current = Math.round(cents * eased) / 100;

                element.textContent = progress < 1
                    ? currency.format(current)
                    : finalText;

                if (progress < 1)
                    requestAnimationFrame(animate);
            }

            requestAnimationFrame(animate);
        });
})();


// Ocean Blue 2.0 — Chart interaction

(() => {
    "use strict";

    const wrapper = document.getElementById(
        "bf-flow-interactive"
    );

    if (!wrapper) return;

    const svg = wrapper.querySelector(".bf-flow-svg");
    const tooltip = document.getElementById("bf-flow-tooltip");

    const selection = document.getElementById(
        "bf-flow-selection"
    );

    const crosshair = document.getElementById(
        "bf-flow-crosshair"
    );

    const halo = document.getElementById(
        "bf-flow-selection-halo"
    );

    const dot = document.getElementById(
        "bf-flow-selection-dot"
    );

    const announcement = document.getElementById(
        "bf-flow-announcement"
    );

    const points = Array.from(
        wrapper.querySelectorAll(".bf-flow-point")
    );

    if (!svg || !tooltip || !selection ||
        !crosshair || !halo || !dot ||
        !announcement || points.length === 0)
        return;

    const fields = Object.fromEntries(
        Array.from(
            tooltip.querySelectorAll("[data-flow-field]"),
            element => [
                element.dataset.flowField,
                element
            ]
        )
    );

    let selectedIndex = -1;

    function positionTooltip(point) {
        const matrix = svg.getScreenCTM();

        if (!matrix) return;

        const position = svg.createSVGPoint();

        position.x = Number(point.getAttribute("cx"));
        position.y = Number(point.getAttribute("cy"));

        const screen = position.matrixTransform(matrix);
        const bounds = wrapper.getBoundingClientRect();

        const x = screen.x - bounds.left;
        const y = screen.y - bounds.top;

        const width = tooltip.offsetWidth;
        const height = tooltip.offsetHeight;

        const left = Math.max(
            0,
            Math.min(
                bounds.width - width,
                x - width / 2
            )
        );

        const preferredTop = y - height - 14;

        const top = Math.max(
            0,
            Math.min(
                Math.max(0, bounds.height - height),
                preferredTop >= 0
                    ? preferredTop
                    : y + 14
            )
        );

        tooltip.style.left = left + "px";
        tooltip.style.top = top + "px";
    }

    function selectPoint(index, announce = false) {
        index = Math.max(
            0,
            Math.min(points.length - 1, index)
        );

        const point = points[index];
        const data = point.dataset;

        selectedIndex = index;

        for (const key of Object.keys(fields)) {
            fields[key].textContent = data[key] || "";
        }

        const x = point.getAttribute("cx");
        const y = point.getAttribute("cy");

        crosshair.setAttribute("x1", x);
        crosshair.setAttribute("x2", x);

        for (const marker of [halo, dot]) {
            marker.setAttribute("cx", x);
            marker.setAttribute("cy", y);
        }

        selection.setAttribute("visibility", "visible");

        positionTooltip(point);
        tooltip.classList.add("is-visible");

        if (announce) {
            const labels = document.getElementById(
                "bf-dashboard-data"
            ).dataset;
            announcement.textContent =
                data.date +
                ". " + labels.balance + ": " + data.balance +
                ". " + labels.income + ": " + data.income +
                ". " + labels.expenses + ": " + data.expenses +
                ". " + labels.net + ": " + data.net;
        }
    }

    function hideSelection() {
        tooltip.classList.remove("is-visible");

        selection.setAttribute(
            "visibility", "hidden"
        );

        selectedIndex = -1;
        announcement.textContent = "";
    }

    function trackPointer(event) {
        const matrix = svg.getScreenCTM();

        if (!matrix) return;

        const cursor = svg.createSVGPoint();

        cursor.x = event.clientX;
        cursor.y = event.clientY;

        const local = cursor.matrixTransform(
            matrix.inverse()
        );

        let nearest = 0;
        let distance = Infinity;

        points.forEach((point, index) => {
            const x = Number(point.getAttribute("cx"));
            const delta = Math.abs(local.x - x);

            if (delta < distance) {
                distance = delta;
                nearest = index;
            }
        });

        if (nearest !== selectedIndex)
            selectPoint(nearest);
    }

    tooltip.hidden = false;

    wrapper.tabIndex = 0;

    svg.addEventListener("pointermove", trackPointer);
    svg.addEventListener("pointerdown", trackPointer);

    svg.addEventListener("pointerleave", event => {
        if (event.pointerType === "mouse")
            hideSelection();
    });

    svg.addEventListener(
        "pointercancel", hideSelection
    );

    wrapper.addEventListener("focus", () => {
        if (selectedIndex < 0)
            selectPoint(points.length - 1, true);
    });

    wrapper.addEventListener("blur", hideSelection);

    wrapper.addEventListener("keydown", event => {
        let next = selectedIndex < 0
            ? points.length - 1
            : selectedIndex;

        switch (event.key) {
            case "ArrowLeft":
                next--;
                break;

            case "ArrowRight":
                next++;
                break;

            case "Home":
                next = 0;
                break;

            case "End":
                next = points.length - 1;
                break;

            case "Escape":
                hideSelection();
                event.preventDefault();
                return;

            default:
                return;
        }

        event.preventDefault();
        selectPoint(next, true);
    });

    document.addEventListener("pointerdown", event => {
        if (!wrapper.contains(event.target))
            hideSelection();
    });

    window.addEventListener("resize", () => {
        if (selectedIndex >= 0)
            positionTooltip(points[selectedIndex]);
    });

    // Remove native tooltips only after enhancement succeeds.
    // The accessible daily values table remains available.

    points.forEach(point =>
        point.querySelector("title")?.remove()
    );
})();
