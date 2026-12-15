(() => {
    "use strict";

    const element = document.getElementById("forecastData");

    if (!element)
        return;

    const showError = () =>
        document.getElementById("forecastChartError")
            ?.classList.remove("d-none");

    if (typeof Chart === "undefined") {
        showError();
        return;
    }

    const currency = new Intl.NumberFormat((document.documentElement.lang === "de-DE" ? "de-DE" : "en-GB"), {
        style: "currency",
        currency: "EUR"
    });

    const compactCurrency = new Intl.NumberFormat((document.documentElement.lang === "de-DE" ? "de-DE" : "en-GB"), {
        style: "currency",
        currency: "EUR",
        notation: "compact",
        maximumFractionDigits: 1
    });

    const reducedMotion = window.matchMedia(
        "(prefers-reduced-motion: reduce)"
    );

    const root = document.documentElement;

    function readTheme() {
        const styles = getComputedStyle(root);

        const color = (name, fallback) =>
            styles.getPropertyValue(name).trim() || fallback;

        return {
            income: color("--bf-income", "#117D65"),
            expense: color("--bf-expense", "#B83D51"),
            muted: color("--bf-muted", "#64748B"),
            border: color("--bf-border", "#DFE7F1"),
            surface: color("--bf-surface", "#FFFFFF"),
            text: color("--bf-text", "#182844")
        };
    }

    try {
        const months = JSON.parse(element.textContent);

        if (!Array.isArray(months) || months.length === 0)
            return;

        let colors = readTheme();

        Chart.defaults.locale = (document.documentElement.lang === "de-DE" ? "de-DE" : "en-GB");

        Chart.defaults.font.family =
            getComputedStyle(document.body).fontFamily;

        const animation = reducedMotion.matches
            ? false
            : { duration: 850, easing: "easeOutQuart" };

        const finalBalance = months.at(-1).cumulativeBalance;

        const projectionColor = finalBalance < 0
            ? "#FFB6AD"
            : finalBalance === 0
                ? "#FCD77D"
                : "#9BC9FA";

        const projectionFill = finalBalance < 0
            ? "rgba(255, 182, 173, .10)"
            : "rgba(155, 201, 250, .10)";

        // Stationary illuminated points, not a live pulse.
        const projectionGlow = {
            id: "projectionGlow",

            beforeDatasetsDraw(chart) {
                const points = chart.getDatasetMeta(0).data;
                const ctx = chart.ctx;

                ctx.save();
                ctx.fillStyle = projectionColor;
                ctx.globalAlpha = .12;

                for (let i = 1; i < points.length; i++) {
                    const point = points[i];

                    if (point.skip)
                        continue;

                    ctx.beginPath();
                    ctx.arc(point.x, point.y, 8, 0, Math.PI * 2);
                    ctx.fill();
                }

                ctx.restore();
            }
        };

        const balanceCanvas =
            document.getElementById("forecastBalanceChart");

        const balanceChart = new Chart(balanceCanvas, {
            type: "line",

            plugins: [projectionGlow],

            data: {
                labels: [
                    element.dataset.start,
                    ...months.map(month => month.label)
                ],

                datasets: [{
                    label: element.dataset.projected,

                    data: [
                        0,
                        ...months.map(m => m.cumulativeBalance)
                    ],

                    borderColor: projectionColor,
                    backgroundColor: projectionFill,

                    pointBackgroundColor: projectionColor,
                    pointBorderColor: "#182844",

                    pointRadius: 4,
                    pointHoverRadius: 6,
                    pointBorderWidth: 1.5,

                    borderWidth: 2,
                    borderDash: [6, 6],
                    tension: 0,

                    fill: "origin"
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation,

                layout: {
                    padding: {
                        top: 12,
                        right: 12,
                        bottom: 4
                    }
                },

                interaction: {
                    mode: "index",
                    intersect: false
                },

                plugins: {
                    legend: { display: false },

                    tooltip: {
                        backgroundColor: "#101E37",
                        titleColor: "#FFFFFF",
                        bodyColor: "#DCE9FA",
                        borderColor: "#5279B2",
                        borderWidth: 1,
                        padding: 12,
                        cornerRadius: 10,
                        displayColors: false,

                        callbacks: {
                            label(context) {
                                if (context.dataIndex === 0)
                                    return element.dataset.initial;

                                return (element.dataset.cumulative + ": ")
                                    + currency.format(context.parsed.y);
                            },

                            afterLabel(context) {
                                if (context.dataIndex === 0)
                                    return element.dataset.notActual;

                                return (element.dataset.monthly + ": ")
                                    + currency.format(
                                        months[context.dataIndex - 1].balance
                                    );
                            }
                        }
                    }
                },

                scales: {
                    x: {
                        ticks: {
                            color: "#C0D3EB",
                            maxRotation: 0,
                            autoSkip: true,
                            maxTicksLimit: 7
                        },

                        grid: { display: false },

                        border: {
                            color: "rgba(155, 201, 250, .18)"
                        }
                    },

                    y: {
                        beginAtZero: true,

                        ticks: {
                            color: "#C0D3EB",
                            maxTicksLimit: 5,

                            callback: value =>
                                compactCurrency.format(value)
                        },

                        grid: {
                            color: "rgba(155, 201, 250, .14)"
                        },

                        border: {
                            display: false,
                            dash: [3, 5]
                        }
                    }
                }
            }
        });

        const comparisonCanvas =
            document.getElementById("forecastComparisonChart");

        const comparisonChart = new Chart(comparisonCanvas, {
            type: "bar",

            data: {
                labels: months.map(m => m.label),

                datasets: [
                    {
                        label: element.dataset.income,
                        data: months.map(m => m.income),
                        backgroundColor: colors.income,
                        borderRadius: 6,
                        maxBarThickness: 36
                    },
                    {
                        label: element.dataset.expenses,
                        data: months.map(m => m.expenses),
                        backgroundColor: colors.expense,
                        borderRadius: 6,
                        maxBarThickness: 36
                    }
                ]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation,

                interaction: {
                    mode: "index",
                    intersect: false
                },

                plugins: {
                    legend: {
                        position: "bottom",
                        labels: {
                            color: colors.muted,
                            usePointStyle: true
                        }
                    },

                    tooltip: {
                        backgroundColor: "#182844",
                        titleColor: "#FFFFFF",
                        bodyColor: "#FFFFFF",
                        padding: 12,
                        cornerRadius: 10,

                        callbacks: {
                            label: context =>
                                context.dataset.label + ": "
                                + currency.format(context.parsed.y)
                        }
                    }
                },

                scales: {
                    x: {
                        ticks: {
                            color: colors.muted,
                            autoSkip: true,
                            maxRotation: 0
                        },

                        grid: { display: false },

                        border: { color: colors.border }
                    },

                    y: {
                        beginAtZero: true,

                        ticks: {
                            color: colors.muted,
                            maxTicksLimit: 6,
                            callback: value =>
                                compactCurrency.format(value)
                        },

                        grid: { color: colors.border },

                        border: { display: false }
                    }
                }
            }
        });

        // The hero intentionally remains navy in both themes.
        // Synchronize the secondary chart with the page theme.

        new MutationObserver(() => {
            colors = readTheme();

            comparisonChart.data.datasets[0].backgroundColor =
                colors.income;

            comparisonChart.data.datasets[1].backgroundColor =
                colors.expense;

            comparisonChart.options.plugins.legend.labels.color =
                colors.muted;

            for (const axis of ["x", "y"]) {
                const scale = comparisonChart.options.scales[axis];

                scale.ticks.color = colors.muted;
                scale.grid.color = colors.border;
                scale.border.color = colors.border;
            }

            comparisonChart.update("none");

        }).observe(root, {
            attributes: true,
            attributeFilter: ["data-bs-theme"]
        });

        const updateMotion = () => {
            if (reducedMotion.matches) {
                for (const chart of [balanceChart, comparisonChart]) {
                    chart.stop();
                    chart.options.animation = false;
                    chart.update("none");
                }
            }
        };

        reducedMotion.addEventListener?.("change", updateMotion);

    } catch (error) {
        console.error("Forecast charts:", error);
        showError();
    }
})();
