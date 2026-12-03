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

    const colors = {
        income: "#198754",
        expenses: "#dc3545",
        balance: "#0d6efd"
    };

    Chart.defaults.locale = "de-DE";

    // Expense distribution by category.
    const expenseCanvas =
        document.getElementById("expenseChart");

    if (expenseCanvas && data.expenses > 0) {

        const categoryColors = data.categories.map(
            (_, index) =>
                `hsl(${(215 + index * 137.5) % 360}, 65%, 48%)`
        );

        new Chart(expenseCanvas, {
            type: "doughnut",

            data: {
                labels: data.categories.map(c => c.name),

                datasets: [{
                    data: data.categories.map(c => c.amount),
                    backgroundColor: categoryColors,
                    borderColor: "#ffffff",
                    borderWidth: 2,
                    hoverOffset: 12
                }]
            },

            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: "62%",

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
                        borderRadius: 4
                    },
                    {
                        label: "Ausgaben",
                        data: data.months.map(m => m.expenses),
                        backgroundColor: colors.expenses,
                        borderRadius: 4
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

                    borderRadius: 4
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
                    backgroundColor: "rgba(13, 110, 253, 0.10)",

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
})();