import { gsap } from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";
import Swiper from "swiper";
import { Navigation, A11y } from "swiper/modules";
import "swiper/css";
import "../../Styles/tienda.css";
import { createIcons, ArrowUpRight, ArrowDown, ArrowLeft, ArrowRight, Plus, Copy,
    ShoppingCart, Hexagon, UserRound, Menu, Search, Ruler, Tag, X } from "lucide";

createIcons({ icons: { ArrowUpRight, ArrowDown, ArrowLeft, ArrowRight, Plus, Copy,
    ShoppingCart, Hexagon, UserRound, Menu, Search, Ruler, Tag, X } });

const elemento = id => document.getElementById(id);
const productos = JSON.parse(elemento("datos").textContent);
const porId = new Map(productos.map(p => [p.id, p]));
const variantes = new Map(productos.flatMap(p => p.variantes.map(v => [v.id, { producto: p, variante: v }])));
const reducir = matchMedia("(prefers-reduced-motion: reduce)");
const soles = precio => "S/ " + precio.toFixed(2);
const reserva = "/tienda/reserva.webp";

function respaldo(img) {
    const ruta = img.dataset.reserva || reserva;
    if (img.getAttribute("src") === reserva) return;
    img.src = img.getAttribute("src") === ruta ? reserva : ruta;
    img.dataset.reserva = reserva;
}
document.addEventListener("error", event => {
    if (event.target instanceof HTMLImageElement) respaldo(event.target);
}, true);
document.querySelectorAll("img[src]").forEach(img => {
    if (img.complete && !img.naturalWidth) respaldo(img);
});

for (const slider of document.querySelectorAll(".swiper")) {
    const seccion = slider.closest("section");
    new Swiper(slider, {
        modules: [Navigation, A11y],
        speed: reducir.matches ? 0 : 550,
        slidesPerView: 1.55,
        spaceBetween: 16,
        breakpoints: { 640: { slidesPerView: 3 }, 1024: { slidesPerView: 4, spaceBetween: 24 } },
        navigation: { prevEl: seccion.querySelector(".prev"), nextEl: seccion.querySelector(".next") },
        a11y: { prevSlideMessage: "Anterior", nextSlideMessage: "Siguiente", slideLabelMessage: "{{index}} de {{slidesLength}}" }
    });
}
gsap.registerPlugin(ScrollTrigger);
gsap.matchMedia().add("(prefers-reduced-motion: no-preference)", () => {
    gsap.from(".mensaje > *", { opacity: 0, y: 18, duration: .8, stagger: .1, ease: "power3.out" });
    gsap.to(".avance", {
        scaleX: 1, ease: "none",
        scrollTrigger: { start: 0, end: "max", scrub: true }
    });
    gsap.timeline({
        defaults: { ease: "none" },
        scrollTrigger: { trigger: ".campana", start: "top top", end: "bottom top", scrub: true }
    })
        .to(".campana picture img", { yPercent: 20, scale: 1.12 }, 0)
        .to(".mensaje", { yPercent: -22 }, 0);

    // Agrupar solo los elementos que entran juntos evita retrasos en catálogos largos.
    ScrollTrigger.batch(".bloque h2, .foto, .ventajas li", {
        start: "top 96%",
        interval: .07,
        batchMax: 6,
        onEnter: elementos => {
            const visibles = elementos.filter(el => el.getClientRects().length && !el.matches(":focus"));
            if (!visibles.length) return;
            gsap.fromTo(visibles, { y: 54, opacity: .12 }, {
                y: 0, opacity: 1, duration: .75, stagger: .085, ease: "power3.out",
                overwrite: "auto", clearProps: "transform,opacity"
            });
        }
    });

    gsap.fromTo(".promocion img", { scale: 1.24, yPercent: -8 }, {
        scale: 1.16, yPercent: 7, ease: "none",
        scrollTrigger: { trigger: ".promocion picture", start: "top bottom", end: "bottom top", scrub: true }
    });
    gsap.from(".promocion div > *", {
        x: 42, opacity: 0, duration: .75, stagger: .12, ease: "power3.out",
        scrollTrigger: { trigger: ".promocion div", start: "top 94%", toggleActions: "play none none reset" }
    });
});

function abrir(id) {
    document.querySelector("dialog[open]")?.close();
    const panel = elemento(id);
    panel.showModal();
    if (!reducir.matches) gsap.fromTo(panel, { xPercent: 100 }, { xPercent: 0, duration: .4, ease: "power3.out" });
}
document.querySelectorAll("dialog").forEach(panel => {
    panel.addEventListener("click", e => {
        if (e.target.closest("a") || e.clientX < panel.getBoundingClientRect().left) panel.close();
    });
});
document.querySelectorAll("[data-abrir]").forEach(btn => btn.onclick = () => {
    if (btn.dataset.abrir === "buscar") buscar();
    abrir(btn.dataset.abrir);
});
function abrirRubro(btn) {
    elemento("titulo-rubro").textContent = btn.textContent.trim();
    const lista = elemento("productos-rubro");
    lista.replaceChildren();
    for (const id of btn.dataset.rubro.split(",").filter(Boolean)) {
        const producto = porId.get(id);
        const item = fila(producto, producto.variantes[0], "button");
        item.onclick = () => detalle(producto);
        lista.append(item);
    }
    if (!lista.childElementCount) lista.textContent = "Aún no hay productos publicados en esta categoría.";
    abrir("rubro");
}
document.querySelectorAll("[data-rubro]").forEach(btn => btn.onclick = () => abrirRubro(btn));
elemento("agricola").onclick = () => abrirRubro(document.querySelector('[data-foto="/tienda/agricola.webp"]'));
elemento("rubro").querySelector("a").onclick = () => document.querySelector('[data-categoria=""]').click();
document.querySelectorAll("[data-categoria]").forEach(btn => btn.onclick = () => {
    const categoria = btn.dataset.categoria;
    document.querySelectorAll("[data-categoria]").forEach(b => b.setAttribute("aria-pressed", b === btn));
    document.querySelectorAll("#catalogo [data-id]").forEach(b => {
        b.hidden = !!categoria && !porId.get(b.dataset.id).categorias.includes(categoria);
    });
    ScrollTrigger.refresh();
});

const carrito = new Map();
const clave = "vasquez.carrito.v1";
try {
    const guardado = JSON.parse(localStorage.getItem(clave) || "{}");
    for (const [id, cantidad] of Object.entries(guardado)) {
        const stock = variantes.get(id)?.variante.stock;
        if (stock && Number.isSafeInteger(cantidad) && cantidad > 0) carrito.set(id, Math.min(stock, cantidad));
    }
} catch { /* El carrito también funciona en memoria. */ }

const selector = elemento("variante");
const agregar = elemento("agregar");
function actualizarVariante() {
    const { producto, variante } = variantes.get(selector.value);
    elemento("imagen").dataset.reserva = producto.imagen;
    elemento("imagen").src = variante.imagen;
    elemento("imagen").alt = producto.nombre + " · " + variante.nombre;
    const disponible = variante.stock - (carrito.get(variante.id) || 0);
    agregar.disabled = disponible <= 0;
    const estado = disponible > 0 ? "Disponible" : variante.stock ? "Todo el stock está en tu carrito" : "Agotado";
    elemento("existencia").textContent = soles(variante.precio) + " · " + estado;
}
selector.onchange = actualizarVariante;
function detalle(p, seleccion) {
    elemento("titulo-detalle").textContent = p.nombre;
    elemento("descripcion").textContent = p.descripcion || p.marca;
    selector.replaceChildren(...p.variantes.map(v => new Option(v.nombre + (v.stock ? "" : " · Agotado"), v.id)));
    if (seleccion) selector.value = seleccion;
    actualizarVariante();
    abrir("detalle");
}
document.querySelectorAll("[data-id]").forEach(btn => btn.onclick = () => detalle(porId.get(btn.dataset.id)));

function fila(p, v, tipo) {
    const contenedor = document.createElement(tipo);
    contenedor.className = "fila";
    const foto = new Image();
    foto.alt = "";
    foto.loading = "lazy";
    foto.dataset.reserva = p.imagen;
    foto.src = v.imagen;
    const texto = document.createElement("span");
    texto.textContent = p.nombre;
    const info = document.createElement("small");
    info.textContent = v.nombre + " · " + soles(v.precio);
    texto.append(info);
    contenedor.append(foto, texto);
    return contenedor;
}
const normalizar = texto => texto.toLowerCase().normalize("NFD").replace(/\p{M}/gu, "");
function buscar() {
    const q = normalizar(elemento("consulta").value.trim());
    const resultados = elemento("resultados");
    resultados.replaceChildren();
    for (const p of productos) {
        const variante = p.variantes.find(v => normalizar([v.sku, v.nombre].join(" ")).includes(q));
        if (!variante && !normalizar([p.nombre, p.marca, ...p.categorias].join(" ")).includes(q)) continue;
        const item = fila(p, variante || p.variantes[0], "button");
        item.onclick = () => detalle(p, variante?.id);
        resultados.append(item);
    }
    if (!resultados.childElementCount) resultados.textContent = "No encontramos productos.";
}
elemento("consulta").oninput = buscar;

function cambiar(id, cantidad) {
    if (cantidad > variantes.get(id).variante.stock) return;
    if (cantidad > 0) carrito.set(id, cantidad);
    else carrito.delete(id);
    try { localStorage.setItem(clave, JSON.stringify(Object.fromEntries(carrito))); }
    catch { /* Mantener la selección durante esta visita. */ }
    pintarBolsa();
}
function pintarBolsa() {
    const lineas = elemento("lineas");
    lineas.replaceChildren();
    let total = 0;
    const pedido = [];
    let indiceFila = 0;
    for (const [id, cantidad] of carrito) {
        const { producto, variante } = variantes.get(id);
        const item = fila(producto, variante, "div");
        const texto = item.lastElementChild;
        for (const paso of [-1, 1]) {
            const boton = document.createElement("button");
            boton.textContent = paso === 1 ? "+" : "−";
            boton.setAttribute("aria-label", (paso === 1 ? "Aumentar " : cantidad === 1 ? "Quitar " : "Disminuir ") + producto.nombre);
            boton.disabled = cantidad + paso > variante.stock;
            const indice = indiceFila * 2 + (paso === 1 ? 1 : 0);
            boton.onclick = () => {
                cambiar(id, cantidad + paso);
                const siguiente = elemento("lineas").querySelectorAll("button")[indice];
                (siguiente?.disabled ? siguiente.previousElementSibling : siguiente || elemento("bolsa").querySelector("button")).focus();
            };
            texto.append(boton);
            if (paso === -1) texto.append(" " + cantidad + " ");
        }
        total += Math.round(variante.precio * 100) * cantidad;
        pedido.push([cantidad + " × " + producto.nombre, variante.nombre, variante.sku, soles(variante.precio)].join(" · "));
        lineas.append(item);
        indiceFila++;
    }
    elemento("contador").textContent = [...carrito.values()].reduce((a, b) => a + b, 0);
    elemento("total").textContent = carrito.size ? "Total " + soles(total / 100) : "Tu carrito está vacío.";
    elemento("estado").textContent = "";
    elemento("copiar").hidden = !carrito.size;
    elemento("copiar").onclick = async () => {
        const resumen = [...pedido, elemento("total").textContent].join("\n");
        try {
            await navigator.clipboard.writeText(resumen);
            elemento("estado").textContent = "Pedido copiado.";
        } catch { elemento("estado").textContent = resumen; }
    };
}
agregar.onclick = () => {
    cambiar(selector.value, (carrito.get(selector.value) || 0) + 1);
    abrir("bolsa");
    if (!reducir.matches) gsap.from("#lineas", { y: 12, opacity: 0, delay: .15, duration: .35 });
};
pintarBolsa();
