import { BarController, BarElement, CategoryScale, Chart, LinearScale, Tooltip } from "chart.js";

Chart.register(BarController, BarElement, CategoryScale, LinearScale, Tooltip);

const detalle = document.getElementById("datos-ventas");
const grafico = document.getElementById("grafico-ventas");
const contenedor = document.querySelector("[data-contenedor-grafico]");
const filas = [...detalle.querySelectorAll("[data-importe]")];
const moneda = new Intl.NumberFormat("es-PE", { style: "currency", currency: "PEN" });

contenedor.hidden = false;
document.querySelector("[data-tamano-grafico]").style.height = `${Math.max(220, filas.length * 28 + 48)}px`;

new Chart(grafico, {
    type: "bar",
    data: {
        labels: filas.map(fila => fila.querySelector("time").textContent),
        datasets: [{
            label: "Ventas",
            data: filas.map(fila => Number(fila.dataset.importe)),
            backgroundColor: "#4f46e5",
            borderRadius: 5,
            maxBarThickness: 19
        }]
    },
    options: {
        indexAxis: "y",
        responsive: true,
        maintainAspectRatio: false,
        animation: matchMedia("(prefers-reduced-motion: reduce)").matches ? false : { duration: 250 },
        scales: {
            x: {
                beginAtZero: true,
                suggestedMax: 1,
                ticks: { maxTicksLimit: 5, callback: valor => moneda.format(valor) }
            },
            y: { grid: { display: false }, ticks: { autoSkip: false } }
        },
        plugins: { tooltip: { callbacks: { label: item => moneda.format(item.parsed.x) } } }
    }
});

detalle.open = false;
