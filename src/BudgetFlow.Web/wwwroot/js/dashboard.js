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

    const currency = new Intl.NumberFormat("de-DE", {
        style: "currency",
        currency: "EUR"
    });

    const percent = new Intl.NumberFormat("de-DE", {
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
                                "Anteil: " +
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
