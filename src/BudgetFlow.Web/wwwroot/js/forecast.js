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

    const colors = {
        income: "#198754",
        expenses: "#dc3545",
        neutral: "#64748b"
    };

    Chart.defaults.locale = "de-DE";

    const finalBalance =
        data[data.length - 1].cumulativeBalance;

    const balanceColor = finalBalance > 0
        ? colors.income
        : finalBalance < 0
            ? colors.expenses
            : colors.neutral;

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

                    pointRadius: 4,
                    pointHoverRadius: 7,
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
                        borderRadius: 4
                    },
                    {
                        label: "Erwartete Ausgaben",
                        data: data.map(month => month.expenses),
                        backgroundColor: colors.expenses,
                        borderRadius: 4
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
})();