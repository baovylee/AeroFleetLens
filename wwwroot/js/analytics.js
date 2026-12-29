"use strict";

const analyticsScript = document.currentScript;

const analyticsUrl = analyticsScript.dataset.analyticsUrl;
const trendsUrl = analyticsScript.dataset.trendsUrl;

const colors = {
    primary: "#2563eb",
    available: "#16a34a",
    inFlight: "#2563eb",
    maintenance: "#d97706",
    parked: "#64748b",
    navy: "#10243d",
    grid: "#e2e8f0",
    muted: "#64748b"
};

let trendChart = null;

document.addEventListener("DOMContentLoaded", initializeDashboard);

async function initializeDashboard() {
    const trendDays = document.getElementById("trendDays");
    
    if (typeof Chart === "undefined") {
        showAnalyticsError(
            "Chart.js could not be loaded.");
        
        trendDays.disabled = true;
        return;
    }
    
    Chart.defaults.font.family = "system-ui, -apple-system, sans-serif";
    
    Chart.defaults.color = colors.muted;
    
    trendDays.addEventListener("change", async function() {
        await loadHistoricalTrends(Number(this.value));
    });
    
    await Promise.all([
        loadAnalytics(),
        loadHistoricalTrends(Number(trendDays.value))
    ]);
}

async function fetchJson(url) {
    const response = await fetch(url, {
        headers: {
            "Accept": "application/json"
        },
        cache: "no-store"
    });
    
    if (!response.ok) {
        throw new Error(
            `Request failed: HTTP ${response.status}`
        );
    }
    
    return await response.json();
}

// Current analytics
async function loadAnalytics() {
    try {
        const data = await fetchJson(analyticsUrl);
        
        createStatusChart(data.statusDistribution);
        
        createManufacturerChart(data.manufacturerDistribution);
        
        createModelChart(data.modelDistribution);
        createAgeChart(data.ageDistribution);
    } catch (error) {
        console.error(error);
        
        showAnalyticsError("Unable to load operational analytics.");
    }
}

// Status doughnut chart

function createStatusChart(data) {
    new Chart(document.getElementById("statusChart"), {
        type : "doughnut",
        data: {
            labels: data.map(item => item.label),
            
            datasets: [{
                data: data.map(item => item.count),
                
                backgroundColor: data.map(item => {
                    switch (item.label) {
                        case "Available":
                            return colors.available;
                            
                        case "In Flight":
                            return colors.inFlight;
                                
                        case "Parked":
                            return colors.parked;

                        case "Maintenance":
                            return colors.maintenance;
                            
                        default:
                            return colors.muted;
                    }
                }),
                
                borderColor: "#ffffff",
                borderWidth: 3,
                hoverOffset: 6
            }]
        },
        
        options: {
            responsive: true,
            maintainAspectRatio: false,
            cutout: "65%",
            
            plugins: {
                legend: {
                    position: "bottom",
                    
                    labels: {
                        padding: 16,
                        usePointStyle: true
                    }
                },
                
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            const item = data[context.dataIndex];
                            
                            return `${item.label}: ${item.count} aircraft
                            (${item.percentage.toFixed(2)}%)`;
                        }
                    }
                }
            }
        }
    });
}

// Manufacturer Chart
function createManufacturerChart(data) {
    createBarChart("manufacturerChart",
        data,
        colors.primary,
        true);
}

// Model Chart
function createModelChart(data) {
    createBarChart(
        "modelChart",
        data,
        "#0891b2",
        true
    );
}

// Age Distribution Chart
function createAgeChart(data) {
    createBarChart(
        "ageChart",
        data,
        "#6366f1",
        false
    );
}

// Reusable Bar Chart
function createBarChart (
    canvasId,
    data,
    backgroundColor,
    horizontal = false
) {
    new Chart(document.getElementById(canvasId), {
        type: "bar",
        data: {
            labels: data.map(item => item.label),
            
            datasets: [{
                label: "Aircraft",
                data: data.map(item => item.count),
                backgroundColor: backgroundColor,
                borderRadius: 5,
                maxBarThickness: 45,
            }]
        },
        
        options: {
            indexAxis: horizontal ? "y" : "x",
            
            responsive: true,
            maintainAspectRatio: false,
            
            plugins: {
                legend: {
                    display: false
                },
                
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            const item = data[context.dataIndex];
                            
                            return `${item.count} aircraft (${item.percentage.toFixed(2)}%)`;
                        }
                    }
                }
            },
            
            scales: {
                x: horizontal ? createNumericAxis() : createCategoryAxis(),
                y: horizontal ? createCategoryAxis() : createNumericAxis()
            }
        }
    });
}

function createCategoryAxis() {
    return {
        grid: {
            display: false
        },
        border: {
            display: false
        }
    };
}

function createNumericAxis() {
    return {
        beginAtZero: true,
        ticks: {
            precision: 0
        },
        grid: {
            color: colors.grid
        },
        border: {
            display: false
        }
    };
}

// historical analytics

async function loadHistoricalTrends(days) {
    const loading = document.getElementById("trendLoading");
    const errorBox = document.getElementById("trendError");
    const chartContainer = document.getElementById("trendChartContainer");
    const trendDays = document.getElementById("trendDays");
    
    loading.classList.remove("d-none");
    errorBox.classList.add("d-none");
    chartContainer.classList.add("d-none");
    
    trendDays.disabled = true;
    
    resetHistoricalStatistics();
    
    try{
        const url = new URL (
            trendsUrl,
            window.location.origin
        );
        
        url.searchParams.set("days", days);
        
        const data = await fetchJson(url);
        updateHistoricalStatistics(data);
        chartContainer.classList.remove("d-none");
        createHistoricalChart(data.dailyStatuses);
    } catch (error) {
        console.error(error);
        chartContainer.classList.add("d-none");
        errorBox.textContent = "Unable to load historical trends.";
        
        errorBox.classList.remove("d-none");
    } finally {
        loading.classList.add("d-none");
        trendDays.disabled = false;
    }
}

// History Summary Statistics
function updateHistoricalStatistics(data) {
    document.getElementById("averageAvailability").textContent = formatPercentage(data.averageAvailabilityRate);
    document.getElementById("averageMaintenance").textContent = formatPercentage(data.averageMaintenanceRate);
    document.getElementById("highestAvailability").textContent = formatPercentage(data.highestAvailabilityRate);
    document.getElementById("lowestAvailability").textContent=formatPercentage(data.lowestAvailabilityRate);
    document.getElementById("trendCoverage").textContent = `Historical data coverage: ${data.daysWithData}/${data.days} days |
    ${data.startDate} to ${data.endDate} (UTC)`;
}

function resetHistoricalStatistics() {
    const ids = [
        "averageAvailability",
        "averageMaintenance",
        "highestAvailability",
        "lowestAvailability",
    ];
    
    ids.forEach((id) => {
        document.getElementById(id).textContent = "--";
    });
    
    document.getElementById("trendCoverage").textContent = "";
}

// Historical Line Chart
function createHistoricalChart(data) {
    if (trendChart != null) {
        trendChart.destroy();
        trendChart = null;
    }
    
    trendChart = new Chart(
        document.getElementById("trendChart"),
        {
            type: "line",
            data: {
                labels: data.map(item => 
                        formatDate(item.date)),
                datasets: [
                    {
                        label: "Availability Rate",
                        data: data.map(item => item.availabilityRate),
                        borderColor: colors.available,
                        backgroundColor: "rgba(22, 163, 74, 0.08)",
                        borderWidth: 2.5,
                        pointRadius: 4,
                        pointHoverRadius: 6,
                        tension: 0,
                        fill: false,
                        spanGaps: false
                    },
                    {
                        label: "Maintenance Rate",
                        data: data.map(item => item.maintenanceRate),
                        borderColor: colors.maintenance,
                        backgroundColor: "rgba(217, 119, 6, 0.08)",
                        borderWidth: 2.5,
                        pointRadius: 4,
                        pointHoverRadius: 6,
                        tension: 0,
                        fill: false,
                        spanGaps: false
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
                        position: "bottom",
                        
                        labels: {
                            usePointStyle: true,
                            padding: 20
                        }
                    },
                    
                    tooltip: {
                        callbacks: {
                            label: function (context) {
                                return `${context.dataset.label}:${formatPercentage(context.raw)}`;
                            }
                        }
                    }
                },
                scales: {
                    x: {
                        grid: {
                            display: false
                        },
                        ticks: {
                            maxTicksLimit: 10,
                            maxRotation: 0
                        },
                        border: {
                            display: false
                        }
                    },
                    y: {
                        min: 0,
                        max: 100,
                        
                        ticks: {
                            stepSize: 20,
                            callback: function (value) {
                                return `${value}%`;
                            }
                        },
                        grid: {
                            color: colors.grid
                        },
                        border: {
                            display: false
                        }
                    }
                }
            }
        }
    );
}

// Utility Functions
function formatPercentage(value) {
    if (value === null || value === undefined) {
        return "N/A";
    }
    
    return `${Number(value).toFixed(2)}%`;
}

function formatDate(value) {
    const date = new Date(`${value}T00:00:00Z`);
    return date.toLocaleDateString("en-US", {
        month: "short",
        day: "numeric",
        timeZone: "UTC",
    });
}

function showAnalyticsError(message) {
    const errorBox = document.getElementById("analyticsError");
    errorBox.textContent = message;
    errorBox.classList.remove("d-none");
}