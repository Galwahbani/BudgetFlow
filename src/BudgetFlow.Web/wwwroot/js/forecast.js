(() => {
    "use strict";

    const dataElement = document.getElementById("forecastData");

    if (!dataElement)
        return;

    if (typeof Chart === "undefined") {
        document.getElementById("forecastChartError")
            ?.classList.remove("d-none");

        return;
    }

    const data = JSON.parse(dataElement.textContent);

    const currency = new Intl.NumberFormat("de-DE", {
        style: "currency",
        currency: "EUR"
    });

    const root = document.documentElement;

    if (!Array.isArray(data) || data.length === 0)
        return;

    const finalBalance =
        data[data.length - 1].cumulativeBalance;

    function readTheme() {
        const styles = getComputedStyle(root);

        const color = name =>
            styles.getPropertyValue(name).trim();

        const dark =
            root.getAttribute("data-bs-theme") === "dark";

        return {
            income: color("--bf-income"),
            expenses: color("--bf-expense"),
            neutral: color("--bf-muted"),
            positive: color("--bf-link"),
            text: color("--bf-text"),
            border: color("--bf-border"),
            surface: color("--bf-surface"),
            tooltipBackground: dark
                ? color("--bf-surface")
                : color("--bf-navy"),
            tooltipText: dark
                ? color("--bf-text")
                : "#FFFFFF"
        };
    }

    let colors = readTheme();

    function forecastColor() {
        return finalBalance > 0
            ? colors.positive
            : finalBalance < 0
                ? colors.expenses
                : colors.neutral;
    }

    let balanceColor = forecastColor();

    Chart.defaults.locale = "de-DE";
    Chart.defaults.color = colors.neutral;
    Chart.defaults.borderColor = colors.border;

    Chart.defaults.font.family =
        getComputedStyle(document.body).fontFamily;

    Chart.defaults.animation.duration =
        window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        ).matches ? 0 : 650;

    Object.assign(Chart.defaults.plugins.tooltip, {
        backgroundColor: colors.tooltipBackground,
        titleColor: colors.tooltipText,
        bodyColor: colors.tooltipText,
        footerColor: colors.tooltipText,
        borderColor: colors.border,
        borderWidth: 1,
        padding: 12,
        cornerRadius: 8
    });

    try {

    const balanceCanvas =
        document.getElementById("forecastBalanceChart");

    if (balanceCanvas) {

        new Chart(balanceCanvas, {
            type: "line",

            data: {
                labels: [
                    "Start",
                    ...data.map(month => month.label)
                ],

                datasets: [{
                    label: "Kumulierter Prognosesaldo",

                    data: [
                        0,
                        ...data.map(
                            month => month.cumulativeBalance
                        )
                    ],

                    borderColor: balanceColor,
                    backgroundColor: balanceColor + "18",

                    borderDash: [6, 4],
                    borderWidth: 3,

                    pointRadius: 3,
                    pointHoverRadius: 6,
                    pointBackgroundColor: balanceColor,

                    tension: 0,
                    fill: true
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,

                interaction: {
                    mode: "index",
                    intersect: false
                },

                plugins: {
                    legend: {
                        display: false
                    },

                    tooltip: {
                        callbacks: {
                            label: context =>
                                "Prognosesaldo: " +
                                currency.format(context.parsed.y),

                            afterLabel: context => {
                                if (context.dataIndex === 0)
                                    return "Beginn der Prognose";

                                const month =
                                    data[context.dataIndex - 1];

                                return "Monatlicher Saldo: " +
                                    currency.format(month.balance);
                            }
                        }
                    }
                },

                scales: {
                    y: {
                        beginAtZero: true,

                        ticks: {
                            callback: value =>
                                currency.format(value)
                        }
                    }
                }
            }
        });
    }

    const comparisonCanvas =
        document.getElementById("forecastComparisonChart");

    if (comparisonCanvas) {

        new Chart(comparisonCanvas, {
            type: "bar",

            data: {
                labels: data.map(month => month.label),

                datasets: [
                    {
                        label: "Erwartete Einnahmen",
                        data: data.map(month => month.income),
                        backgroundColor: colors.income,
                        borderRadius: 6
                    },
                    {
                        label: "Erwartete Ausgaben",
                        data: data.map(month => month.expenses),
                        backgroundColor: colors.expenses,
                        borderRadius: 6
                    }
                ]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,

                interaction: {
                    mode: "index",
                    intersect: false
                },

                plugins: {
                    legend: {
                        position: "bottom"
                    },

                    tooltip: {
                        callbacks: {
                            label: context =>
                                context.dataset.label + ": " +
                                currency.format(context.parsed.y),

                            footer: items => {
                                const month =
                                    data[items[0].dataIndex];

                                return "Erwarteter Saldo: " +
                                    currency.format(month.balance);
                            }
                        }
                    }
                },

                scales: {
                    y: {
                        beginAtZero: true,

                        ticks: {
                            callback: value =>
                                currency.format(value)
                        }
                    }
                }
            }
        });
    }
    } catch (error) {
        console.error("Forecast charts:", error);

        document.getElementById("forecastChartError")
            ?.classList.remove("d-none");

        return;
    }

    function updateChartTheme() {

        colors = readTheme();
        balanceColor = forecastColor();

        Chart.defaults.color = colors.neutral;
        Chart.defaults.borderColor = colors.border;

        const balanceChart =
            Chart.getChart("forecastBalanceChart");

        if (balanceChart) {

            const dataset = balanceChart.data.datasets[0];

            dataset.borderColor = balanceColor;
            dataset.backgroundColor = balanceColor + "18";
            dataset.pointBackgroundColor = balanceColor;
        }

        const comparisonChart =
            Chart.getChart("forecastComparisonChart");

        if (comparisonChart) {

            const datasets = comparisonChart.data.datasets;

            datasets[0].backgroundColor = colors.income;
            datasets[1].backgroundColor = colors.expenses;
        }

        const charts = [
            balanceChart,
            comparisonChart
        ].filter(Boolean);

        charts.forEach(chart => {

            const options = chart.options;

            options.color = colors.neutral;

            options.plugins.legend.labels.color =
                colors.neutral;

            Object.assign(options.plugins.tooltip, {
                backgroundColor: colors.tooltipBackground,
                titleColor: colors.tooltipText,
                bodyColor: colors.tooltipText,
                footerColor: colors.tooltipText,
                borderColor: colors.border
            });

            for (const axis of ["x", "y"]) {
                const scale = options.scales?.[axis];

                if (!scale)
                    continue;

                scale.ticks.color = colors.neutral;
                scale.grid.color = colors.border;
                scale.border.color = colors.border;
            }

            chart.update("none");
        });
    }

    new MutationObserver(updateChartTheme).observe(root, {
        attributes: true,
        attributeFilter: ["data-bs-theme"]
    });

})();
