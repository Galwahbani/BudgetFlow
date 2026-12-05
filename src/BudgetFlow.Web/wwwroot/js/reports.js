(() => {
    "use strict";

    const dataElement = document.getElementById("reportData");

    if (!dataElement)
        return;

    if (typeof Chart === "undefined") {
        document.getElementById("chartError")
            ?.classList.remove("d-none");

        return;
    }

    const data = JSON.parse(dataElement.textContent);

    const currency = new Intl.NumberFormat("de-DE", {
        style: "currency",
        currency: "EUR"
    });

    const percentage = new Intl.NumberFormat("de-DE", {
        style: "percent",
        minimumFractionDigits: 1,
        maximumFractionDigits: 1
    });

    const root = document.documentElement;

    function readTheme() {
        const styles = getComputedStyle(root);

        const color = name =>
            styles.getPropertyValue(name).trim();

        const dark =
            root.getAttribute("data-bs-theme") === "dark";

        return {
            income: color("--bf-income"),
            expenses: color("--bf-expense"),
            balance: color("--bf-link"),
            text: color("--bf-text"),
            muted: color("--bf-muted"),
            surface: color("--bf-surface"),
            border: color("--bf-border"),
            fill: dark
                ? "rgba(102, 150, 232, .15)"
                : "rgba(55, 105, 198, .09)",
            tooltipBackground: dark
                ? color("--bf-surface")
                : color("--bf-navy"),
            tooltipText: dark
                ? color("--bf-text")
                : "#FFFFFF",
            categories: [
                color("--bf-primary"),
                color("--bf-secondary"),
                color("--bf-chart-teal"),
                color("--bf-chart-purple"),
                color("--bf-chart-amber"),
                color("--bf-chart-slate")
            ]
        };
    }

    let colors = readTheme();

    function getCategoryColors() {
        return data.categories.map((_, index) =>
            colors.categories[index % colors.categories.length]
        );
    }

    Chart.defaults.locale = "de-DE";
    Chart.defaults.color = colors.muted;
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
        borderColor: colors.border,
        borderWidth: 1,
        padding: 12,
        cornerRadius: 8
    });

    // Display the actual total inside the doughnut.
    const expenseCenter = {
        id: "expenseCenter",

        afterDatasetsDraw(chart) {
            const arc = chart.getDatasetMeta(0).data[0];

            if (!arc || !arc.innerRadius)
                return;

            const ctx = chart.ctx;
            const amount = currency.format(data.expenses);
            const fontFamily = Chart.defaults.font.family;

            let fontSize = 20;

            ctx.save();

            ctx.textAlign = "center";
            ctx.textBaseline = "middle";

            ctx.font = `700 ${fontSize}px ${fontFamily}`;

            while (
                ctx.measureText(amount).width >
                    arc.innerRadius * 1.65
                && fontSize > 8
            ) {
                fontSize--;
                ctx.font = `700 ${fontSize}px ${fontFamily}`;
            }

            ctx.fillStyle = colors.text;
            ctx.fillText(amount, arc.x, arc.y - 7);

            ctx.font = `400 12px ${fontFamily}`;
            ctx.fillStyle = colors.muted;
            ctx.fillText("Gesamt", arc.x, arc.y + 13);

            ctx.restore();
        }
    };

    try {

    // Expense distribution by category.
    const expenseCanvas =
        document.getElementById("expenseChart");

    if (expenseCanvas && data.expenses > 0) {

        const categoryColors = getCategoryColors();

        new Chart(expenseCanvas, {
            type: "doughnut",
            plugins: [expenseCenter],

            data: {
                labels: data.categories.map(c => c.name),

                datasets: [{
                    data: data.categories.map(c => c.amount),
                    backgroundColor: categoryColors,
                    borderColor: colors.surface,
                    borderWidth: 2,
                    hoverOffset: 8
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: "72%",

                plugins: {
                    legend: {
                        position: "bottom",

                        // Keep all categories visible.
                        onClick: () => {}
                    },

                    tooltip: {
                        callbacks: {
                            title: items =>
                                items[0]?.label ?? "",

                            label: context =>
                                "Ausgaben: " +
                                currency.format(context.raw),

                            afterLabel: context =>
                                "Anteil: " +
                                percentage.format(
                                    context.raw / data.expenses
                                )
                        }
                    }
                }
            }
        });
    }

    // Income and expense comparison.
    const comparisonCanvas =
        document.getElementById("comparisonChart");

    if (comparisonCanvas) {

        const comparisonData = data.isYearly
            ? {
                labels: data.months.map(m => m.name),

                datasets: [
                    {
                        label: "Einnahmen",
                        data: data.months.map(m => m.income),
                        backgroundColor: colors.income,
                        borderRadius: 6
                    },
                    {
                        label: "Ausgaben",
                        data: data.months.map(m => m.expenses),
                        backgroundColor: colors.expenses,
                        borderRadius: 6
                    }
                ]
            }
            : {
                labels: ["Einnahmen", "Ausgaben", "Saldo"],

                datasets: [{
                    label: "Betrag",

                    data: [
                        data.income,
                        data.expenses,
                        data.balance
                    ],

                    backgroundColor: [
                        colors.income,
                        colors.expenses,
                        data.balance < 0
                            ? colors.expenses
                            : colors.balance
                    ],

                    borderRadius: 6
                }]
            };

        new Chart(comparisonCanvas, {
            type: "bar",
            data: comparisonData,

            options: {
                responsive: true,
                maintainAspectRatio: false,

                interaction: {
                    mode: "index",
                    intersect: false
                },

                plugins: {
                    legend: {
                        display: data.isYearly,
                        position: "bottom"
                    },

                    tooltip: {
                        callbacks: {
                            label: context =>
                                context.dataset.label + ": " +
                                currency.format(context.parsed.y)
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

    // Monthly balance development for annual reports.
    const balanceCanvas =
        document.getElementById("balanceChart");

    if (balanceCanvas) {

        new Chart(balanceCanvas, {
            type: "line",

            data: {
                labels: data.months.map(m => m.name),

                datasets: [{
                    label: "Monatlicher Saldo",
                    data: data.months.map(m => m.balance),

                    borderColor: colors.balance,
                    backgroundColor: colors.fill,

                    pointBackgroundColor: data.months.map(
                        m => m.balance < 0
                            ? colors.expenses
                            : colors.income
                    ),

                    pointRadius: 4,
                    pointHoverRadius: 7,
                    borderWidth: 2,
                    tension: 0.2,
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
                                "Saldo: " +
                                currency.format(context.parsed.y)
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
        console.error("Reports charts:", error);

        document.getElementById("chartError")
            ?.classList.remove("d-none");

        return;
    }

    // Synchronize all charts when the theme changes.
    function updateChartTheme() {

        colors = readTheme();

        Chart.defaults.color = colors.muted;
        Chart.defaults.borderColor = colors.border;

        const expenseChart = Chart.getChart("expenseChart");

        if (expenseChart) {
            const dataset = expenseChart.data.datasets[0];

            dataset.backgroundColor = getCategoryColors();
            dataset.borderColor = colors.surface;
        }

        const comparisonChart =
            Chart.getChart("comparisonChart");

        if (comparisonChart) {

            const datasets = comparisonChart.data.datasets;

            if (data.isYearly) {
                datasets[0].backgroundColor = colors.income;
                datasets[1].backgroundColor = colors.expenses;
            } else {
                datasets[0].backgroundColor = [
                    colors.income,
                    colors.expenses,
                    data.balance < 0
                        ? colors.expenses
                        : colors.balance
                ];
            }
        }

        const balanceChart = Chart.getChart("balanceChart");

        if (balanceChart) {

            const dataset = balanceChart.data.datasets[0];

            dataset.borderColor = colors.balance;
            dataset.backgroundColor = colors.fill;

            dataset.pointBackgroundColor = data.months.map(
                month => month.balance < 0
                    ? colors.expenses
                    : colors.income
            );
        }

        const charts = [
            expenseChart,
            comparisonChart,
            balanceChart
        ].filter(Boolean);

        charts.forEach(chart => {

            const options = chart.options;

            options.color = colors.muted;

            options.plugins.legend.labels.color =
                colors.muted;

            Object.assign(options.plugins.tooltip, {
                backgroundColor: colors.tooltipBackground,
                titleColor: colors.tooltipText,
                bodyColor: colors.tooltipText,
                borderColor: colors.border
            });

            for (const axis of ["x", "y"]) {
                const scale = options.scales?.[axis];

                if (!scale)
                    continue;

                scale.ticks.color = colors.muted;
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
