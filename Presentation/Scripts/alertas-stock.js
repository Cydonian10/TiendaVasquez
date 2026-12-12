import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr";

const configuracion = document.getElementById("alertas-stock");
const panel = document.getElementById("stock-bajo-dashboard");
const formato = new Intl.NumberFormat("es-PE", { maximumFractionDigits: 4 });
const conexion = new HubConnectionBuilder()
    .withUrl(configuracion.dataset.hubUrl)
    .configureLogging(LogLevel.Warning)
    .withAutomaticReconnect()
    .build();

let esperaActualizacion;
let consultaActual;
function actualizarStock() {
    if (!panel) return;

    clearTimeout(esperaActualizacion);
    esperaActualizacion = setTimeout(async () => {
        consultaActual?.abort();
        consultaActual = new AbortController();
        try {
            const respuesta = await fetch(panel.dataset.stockUrl, { signal: consultaActual.signal, cache: "no-store" });
            if (respuesta.ok && !respuesta.redirected)
                panel.querySelector("[data-lista-stock]").innerHTML = await respuesta.text();
        } catch (error) {
            if (error.name !== "AbortError")
                console.warn("No se pudo actualizar la lista de stock bajo.", error);
        }
    }, 250);
}

conexion.on("StockBajo", variantes => {
    const primero = variantes[0];
    if (!primero) return;

    const aviso = `Stock bajo: ${primero.producto} (${primero.sku}). Quedan ${formato.format(primero.stock)}; mínimo ${formato.format(primero.minimo)}.`;
    const otros = variantes.length - 1;
    window.alertas?.warning(otros > 0 ? `${aviso} Hay ${otros} más. Revisa el dashboard.` : aviso, 8000);
    actualizarStock();
});

let reintentos = 0;
async function iniciar() {
    try {
        await conexion.start();
        reintentos = 0;
        actualizarStock();
    } catch {
        reintentos++;
        setTimeout(iniciar, Math.min(60000, 5000 * reintentos));
    }
}
conexion.onreconnected(actualizarStock);
conexion.onclose(iniciar);
iniciar();
