(() => {
    const raiz = document.getElementById("punto-venta");
    if (!raiz) return;

    const porId = (id) => document.getElementById(id);
    const filtros = porId("filtros-venta");
    const buscar = porId("venta-buscar");
    const tarjetas = porId("tarjetas-catalogo");
    const estadoCatalogo = porId("estado-catalogo");
    const reintentar = porId("reintentar-catalogo");
    const anterior = porId("catalogo-anterior");
    const siguiente = porId("catalogo-siguiente");
    const dialogo = porId("elegir-presentacion");
    const selectorVariante = porId("presentacion-variante");
    const selectorUnidad = porId("presentacion-unidad");
    const cantidadPresentacion = porId("presentacion-cantidad");
    const formVenta = porId("cobrar-venta");
    const medio = porId("venta-medio");
    const efectivo = porId("venta-efectivo");
    const registrar = porId("registrar-venta");
    const contenedorLineas = porId("lineas-venta");
    const lineas = new Map();
    const formatoEnteros = new Intl.NumberFormat("es-PE");
    const escala = 10000n;
    const maximo = 999999999999999999n;

    let pagina = 1;
    let consulta;
    let esperaBusqueda;
    let productoActual;
    let enviando = false;
    let pagoVisible = false;

    function aEntero(valor, decimales) {
        const texto = valor.trim().replace(",", ".");
        const partes = /^(\d+)(?:\.(\d*))?$/.exec(texto);
        if (!partes || (partes[2]?.length ?? 0) > decimales) return null;
        const entero = BigInt(partes[1] + (partes[2] ?? "").padEnd(decimales, "0"));
        return entero <= maximo ? entero : null;
    }

    function aDecimal(entero, decimales) {
        const texto = entero.toString().padStart(decimales + 1, "0");
        return texto.slice(0, -decimales) + "." + texto.slice(-decimales);
    }

    const cantidadTexto = (valor) => aDecimal(valor, 4).replace(/\.?0+$/, "");
    const soles = (centimos) => `S/ ${formatoEnteros.format(centimos / 100n)}.${(centimos % 100n).toString().padStart(2, "0")}`;
    const redondear = (valor) => (valor + escala / 2n) / escala;
    const cantidadLinea = (linea) => aEntero(linea.cantidad, 4);
    const stockVariante = (variante) => aEntero(variante.stock, 4);
    const clave = (variante, unidad) => `${variante.id}/${unidad.id}`;

    function consumoOtrasLineas(variante, excluir) {
        let consumo = 0n;
        for (const [id, linea] of lineas) {
            if (id !== excluir && linea.variante.id === variante.id)
                consumo += (cantidadLinea(linea) ?? 0n) * linea.factor;
        }
        return consumo;
    }

    async function cargarCatalogo(destino = 1) {
        clearTimeout(esperaBusqueda);
        consulta?.abort();
        const solicitud = new AbortController();
        consulta = solicitud;
        const url = new URL(raiz.dataset.catalogo, location.href);
        for (const [nombre, valor] of new FormData(filtros)) {
            if (valor.trim()) url.searchParams.set(nombre, valor.trim());
        }
        url.searchParams.set("pagina", destino);
        tarjetas.setAttribute("aria-busy", "true");
        tarjetas.replaceChildren();
        estadoCatalogo.textContent = "Cargando catálogo…";
        estadoCatalogo.classList.remove("hidden");
        reintentar.classList.add("hidden");
        reintentar.classList.remove("block");
        anterior.disabled = true;
        siguiente.disabled = true;
        try {
            const respuesta = await fetch(url, { signal: solicitud.signal });
            if (!respuesta.ok || respuesta.redirected) throw new Error();
            const catalogo = await respuesta.json();
            if (solicitud.signal.aborted) return;
            pagina = catalogo.pagina;
            tarjetas.replaceChildren(...catalogo.productos.map(tarjetaProducto));
            estadoCatalogo.textContent = "No se encontraron productos con estos filtros.";
            estadoCatalogo.classList.toggle("hidden", catalogo.total > 0);
            porId("cuenta-catalogo").textContent = catalogo.total === 1 ? "1 producto" : `${catalogo.total} productos`;
            porId("pagina-catalogo").textContent = `${pagina} / ${catalogo.totalPaginas}`;
            anterior.disabled = pagina <= 1;
            siguiente.disabled = pagina >= catalogo.totalPaginas;
        } catch {
            if (solicitud.signal.aborted) return;
            estadoCatalogo.textContent = "No se pudo cargar el catálogo.";
            porId("cuenta-catalogo").textContent = "";
            reintentar.classList.remove("hidden");
            reintentar.classList.add("block");
        } finally {
            if (!solicitud.signal.aborted) tarjetas.setAttribute("aria-busy", "false");
        }
    }

    function tarjetaProducto(producto) {
        const tarjeta = porId("plantilla-producto").content.firstElementChild.cloneNode(true);
        tarjeta.querySelector("[data-nombre]").textContent = producto.nombre;
        tarjeta.querySelector("[data-marca]").textContent = [producto.marca, ...producto.categorias].join(" · ");
        const precios = producto.variantes.filter((v) => stockVariante(v) > 0n).map((v) => aEntero(v.precio, 2));
        if (precios.length) {
            const minimo = precios.reduce((menor, precio) => precio < menor ? precio : menor);
            tarjeta.querySelector("[data-precio]").textContent = precios.some((p) => p !== minimo) ? `Desde ${soles(minimo)}` : soles(minimo);
        } else {
            tarjeta.querySelector("[data-precio]").textContent = "Agotado";
            tarjeta.querySelector("[data-agregar]").classList.add("hidden");
            tarjeta.disabled = true;
        }
        if (producto.imagen) {
            const imagen = tarjeta.querySelector("img");
            imagen.addEventListener("load", () => imagen.classList.remove("opacity-0"), { once: true });
            imagen.src = producto.imagen;
        }
        tarjeta.addEventListener("click", () => abrirProducto(producto));
        return tarjeta;
    }

    function abrirProducto(producto) {
        if (enviando) return;
        productoActual = producto;
        porId("titulo-presentacion").textContent = producto.nombre;
        porId("marca-presentacion").textContent = producto.marca;
        selectorVariante.replaceChildren(...producto.variantes.map((variante) => {
            const texto = [variante.nombre, variante.sku, stockVariante(variante) === 0n ? "Agotada" : ""].filter(Boolean).join(" · ");
            return new Option(texto, variante.id);
        }));
        const sku = buscar.value.trim().toLowerCase();
        const exacta = producto.variantes.find((v) => v.sku.toLowerCase() === sku);
        const porSku = sku && producto.variantes.find((v) => v.sku.toLowerCase().includes(sku) && stockVariante(v) > 0n);
        selectorVariante.value = (exacta || porSku || producto.variantes.find((v) => stockVariante(v) > 0n)).id;
        const principal = producto.unidades.find((u) => u.principal);
        selectorUnidad.replaceChildren(...producto.unidades.map((unidad) => new Option(
            unidad.principal ? `${unidad.nombre} · Principal` : unidad.nombre, unidad.id)));
        selectorUnidad.value = principal.id;
        cantidadPresentacion.value = "1";
        actualizarPresentacion();
        dialogo.showModal();
    }

    function actualizarPresentacion() {
        const variante = productoActual.variantes.find((v) => v.id === selectorVariante.value);
        const unidad = productoActual.unidades.find((u) => u.id === selectorUnidad.value);
        const id = clave(variante, unidad);
        const anterior = lineas.get(id);
        const cantidad = aEntero(cantidadPresentacion.value, 4);
        const principal = productoActual.unidades.find((u) => u.principal);
        const factor = aEntero(unidad.factor, 4);
        const precio = redondear(aEntero(variante.precio, 2) * factor);
        const disponible = stockVariante(variante) * escala - consumoOtrasLineas(variante);
        const consumo = (cantidad ?? 0n) * factor;
        let error = "";
        if (cantidad === null || cantidad === 0n) error = "Ingresa una cantidad positiva con hasta cuatro decimales.";
        else if (consumo % escala !== 0n) error = "Ajusta la cantidad para que la conversión tenga hasta cuatro decimales.";
        else if (anterior && cantidadLinea(anterior) === null) error = "Corrige primero la cantidad de esta línea en la venta.";
        else if (anterior && (anterior.variante.precio !== variante.precio || anterior.factor !== factor))
            error = "El precio o la presentación cambió. Quita la línea anterior para agregarla de nuevo.";
        else if (consumo > disponible) error = "Stock insuficiente para esta cantidad.";
        else if (precio > maximo || redondear(precio * cantidad) > maximo) error = "El importe supera el valor permitido.";
        else if (!anterior && lineas.size >= 100) error = "La venta admite hasta 100 líneas.";

        const conversion = unidad.principal ? "" : `1 ${unidad.nombre} = ${unidad.factor} ${principal.nombre}. `;
        porId("stock-presentacion").textContent = `${conversion}Disponible: ${cantidadTexto(disponible > 0n ? disponible / escala : 0n)} (${principal.nombre}).`;
        porId("precio-presentacion").textContent = soles(precio);
        porId("subtotal-presentacion").textContent = cantidad === null ? "—" : soles(redondear(precio * cantidad));
        porId("error-presentacion").textContent = error;
        porId("confirmar-presentacion").disabled = Boolean(error);
        return error ? null : { id, producto: productoActual.nombre, variante, unidad, factor, precio,
            umbralDescuento: aEntero(productoActual.descuento.umbral ?? "", 4),
            montoSugerido: aEntero(productoActual.descuento.monto ?? "", 2),
            cantidad: cantidadTexto((anterior ? cantidadLinea(anterior) : 0n) + cantidad) };
    }

    function crearLinea(linea) {
        const fila = porId("plantilla-linea").content.firstElementChild.cloneNode(true);
        fila.querySelector("[data-producto]").textContent = linea.producto;
        fila.querySelector("[data-descripcion]").textContent =
            [linea.variante.nombre, linea.variante.sku, `${linea.unidad.nombre} · ${soles(linea.precio)} c/u`].filter(Boolean).join(" · ");
        const quitar = fila.querySelector("[data-quitar]");
        quitar.setAttribute("aria-label", `Quitar ${linea.producto}, ${linea.variante.sku}, ${linea.unidad.nombre}`);
        quitar.addEventListener("click", () => {
            lineas.delete(linea.id);
            fila.remove();
            (contenedorLineas.querySelector("[data-quitar]") ?? porId("titulo-venta-actual")).focus();
            actualizarTotales();
        });

        const control = fila.querySelector("[data-cantidad]");
        control.id = `cantidad-${linea.id.replace("/", "-")}`;
        control.value = linea.cantidad;
        fila.querySelector("label").htmlFor = control.id;
        fila.querySelector("[data-etiqueta-linea]").textContent = ` de ${linea.producto}, ${linea.variante.sku}, ${linea.unidad.nombre}`;
        const error = fila.querySelector("[data-error-linea]");
        error.id = `${control.id}-error`;
        control.setAttribute("aria-describedby", error.id);
        control.addEventListener("input", () => {
            linea.cantidad = control.value;
            actualizarTotales();
        });
        const menos = fila.querySelector("[data-disminuir]");
        const mas = fila.querySelector("[data-aumentar]");
        for (const [boton, cambio] of [[menos, -escala], [mas, escala]]) {
            boton.addEventListener("click", () => {
                const cantidad = (cantidadLinea(linea) ?? 0n) + cambio;
                if (cantidad <= 0n || cantidad > maximo) return;
                control.value = linea.cantidad = cantidadTexto(cantidad);
                actualizarTotales();
            });
        }
        const manual = fila.querySelector("[data-descuento-manual]");
        const errorDescuento = fila.querySelector("[data-descuento-error]");
        manual.id = `descuento-${control.id}`;
        errorDescuento.id = `${manual.id}-error`;
        manual.setAttribute("aria-describedby", errorDescuento.id);
        fila.querySelector("[data-descuento-etiqueta]").htmlFor = manual.id;
        manual.addEventListener("input", () => {
            linea.volumen = false;
            linea.descuentoRetirado = false;
            actualizarTotales();
        });

        fila.querySelector("[data-descuento-sugerido]").addEventListener("click", () => {
            linea.volumen = !linea.volumen;
            linea.descuentoRetirado = false;
            manual.value = "";
            actualizarTotales();
        });

        linea.fila = fila;
        contenedorLineas.append(fila);
    }

    function actualizarDescuento(linea, cantidad, subtotal, consumoVariante) {
        const manual = linea.fila.querySelector("[data-descuento-manual]");
        const sugerencia = linea.fila.querySelector("[data-descuento-sugerido]");
        const { umbralDescuento, montoSugerido } = linea;
        const aplica = umbralDescuento !== null && montoSugerido !== null &&
            consumoVariante >= umbralDescuento * escala && subtotal >= montoSugerido;
        if (linea.volumen && !aplica) {
            linea.volumen = false;
            linea.descuentoRetirado = true;
            if (document.activeElement === sugerencia)
                linea.fila.querySelector("summary").focus();
        }

        sugerencia.classList.toggle("hidden", !aplica);
        sugerencia.textContent = !aplica ? "" : linea.volumen
            ? `Quitar descuento por volumen (${soles(montoSugerido)})`
            : `Aplicar ${soles(montoSugerido)} por volumen`;

        const unitario = manual.value.trim() ? aEntero(manual.value, 2) : 0n;
        const error = unitario === null
            ? "Ingresa un monto con hasta dos decimales."
            : unitario > linea.precio ? "El descuento por unidad supera su precio." : "";
        manual.setAttribute("aria-invalid", Boolean(error).toString());
        linea.fila.querySelector("[data-descuento-error]").textContent = error;
        linea.descuentoUnitario = !error && unitario > 0n ? unitario : null;
        const descuento = linea.volumen ? montoSugerido : redondear((linea.descuentoUnitario ?? 0n) * (cantidad ?? 0n));
        const estado = linea.fila.querySelector("[data-descuento-estado]");
        estado.textContent = descuento > 0n ? `Descuento aplicado: ${soles(descuento)}`
            : linea.descuentoRetirado ? "Se retiró el descuento por volumen porque la línea dejó de cumplir las condiciones." : "";

        return { descuento, error };
    }

    function actualizarTotales() {
        let total = 0n;
        let subtotalVenta = 0n;
        let descuentos = 0n;
        let carritoInvalido = false;
        for (const linea of lineas.values()) {
            const cantidad = cantidadLinea(linea);
            const consumo = (cantidad ?? 0n) * linea.factor;
            const subtotal = redondear((cantidad ?? 0n) * linea.precio);
            const otrasLineas = consumoOtrasLineas(linea.variante, linea.id);
            const disponible = stockVariante(linea.variante) * escala - otrasLineas;
            let error = "";
            if (cantidad === null || cantidad === 0n) error = "Ingresa una cantidad positiva.";
            else if (consumo % escala !== 0n) error = "La conversión admite hasta cuatro decimales.";
            else if (consumo > disponible) error = "Stock insuficiente para esta variante.";
            else if (subtotal > maximo) error = "El importe supera el valor permitido.";
            linea.fila.querySelector("[data-error-linea]").textContent = error;
            linea.fila.querySelector("[data-cantidad]").setAttribute("aria-invalid", Boolean(error).toString());
            const ajuste = actualizarDescuento(linea, cantidad, subtotal, consumo + otrasLineas);
            const neto = subtotal - ajuste.descuento;
            linea.fila.querySelector("[data-subtotal]").textContent = cantidad === null ? "—" : soles(neto);
            linea.fila.querySelector("[data-disminuir]").disabled = cantidad === null || cantidad <= escala;
            carritoInvalido ||= Boolean(error || ajuste.error);
            subtotalVenta += subtotal;
            descuentos += ajuste.descuento;
            total += neto;
        }

        const esEfectivo = medio.value === "efectivo";
        const recibido = esEfectivo ? aEntero(efectivo.value, 2) : null;
        const suficiente = recibido !== null && recibido >= total;
        const mensajeEfectivo = esEfectivo && efectivo.value.trim()
            ? recibido === null ? "Ingresa un monto con hasta dos decimales." : suficiente ? "" : "El efectivo recibido no cubre el total."
            : "";
        porId("grupo-efectivo").classList.toggle("hidden", !esEfectivo);
        porId("grupo-vuelto").classList.toggle("hidden", !esEfectivo);
        efectivo.disabled = !esEfectivo;
        efectivo.setAttribute("aria-invalid", Boolean(mensajeEfectivo).toString());
        porId("estado-efectivo").textContent = mensajeEfectivo;
        porId("venta-vuelto").textContent = suficiente && lineas.size ? soles(recibido - total) : "—";
        porId("resumen-subtotal").classList.toggle("hidden", descuentos === 0n);
        porId("resumen-descuento").classList.toggle("hidden", descuentos === 0n);
        porId("venta-subtotal").textContent = soles(subtotalVenta);
        porId("venta-descuento").textContent = `−${soles(descuentos)}`;
        porId("venta-total").textContent = soles(total);
        porId("total-movil").textContent = soles(total);
        porId("cuenta-venta").textContent = lineas.size === 1 ? "1 línea" : `${lineas.size} líneas`;
        porId("cuenta-movil").textContent = `(${lineas.size})`;
        porId("venta-vacia").classList.toggle("hidden", lineas.size > 0);
        actualizarAccesoMovil();
        if (total > maximo) mostrarError("El total supera el importe permitido.");
        else if (porId("error-venta").textContent === "El total supera el importe permitido.") mostrarError("");

        const valido = lineas.size > 0 && !carritoInvalido && total <= maximo && (!esEfectivo || suficiente);
        registrar.disabled = enviando || !valido;
        return { valido, recibido };
    }

    function mostrarError(mensaje) {
        const alerta = porId("error-venta");
        alerta.textContent = mensaje;
        alerta.classList.toggle("hidden", !mensaje);
    }

    function actualizarAccesoMovil() {
        porId("venta-movil").classList.toggle("hidden", lineas.size === 0 || pagoVisible);
    }

    buscar.addEventListener("input", () => {
        clearTimeout(esperaBusqueda);
        esperaBusqueda = setTimeout(() => cargarCatalogo(), 250);
    });
    filtros.addEventListener("submit", (evento) => { evento.preventDefault(); cargarCatalogo(); });
    filtros.addEventListener("change", (evento) => { if (evento.target.matches("select")) cargarCatalogo(); });
    anterior.addEventListener("click", () => cargarCatalogo(pagina - 1));
    siguiente.addEventListener("click", () => cargarCatalogo(pagina + 1));
    reintentar.addEventListener("click", () => cargarCatalogo(pagina));

    porId("abrir-recientes").addEventListener("click", () => porId("tickets-recientes").showModal());
    selectorVariante.addEventListener("change", actualizarPresentacion);
    selectorUnidad.addEventListener("change", actualizarPresentacion);
    cantidadPresentacion.addEventListener("input", actualizarPresentacion);
    porId("agregar-presentacion").addEventListener("submit", (evento) => {
        evento.preventDefault();
        const linea = actualizarPresentacion();
        if (!linea || enviando) return;
        const existente = lineas.get(linea.id);
        if (existente) {
            existente.cantidad = linea.cantidad;
            if (existente.volumen && existente.montoSugerido !== linea.montoSugerido) {
                existente.volumen = false;
                existente.descuentoRetirado = true;
            }
            existente.umbralDescuento = linea.umbralDescuento;
            existente.montoSugerido = linea.montoSugerido;
            existente.fila.querySelector("[data-cantidad]").value = linea.cantidad;
        } else {
            lineas.set(linea.id, linea);
            crearLinea(linea);
        }
        mostrarError("");
        actualizarTotales();
        dialogo.close();
    });

    new IntersectionObserver(([entrada]) => {
        pagoVisible = entrada.isIntersecting;
        actualizarAccesoMovil();
    }, { threshold: 0.5 }).observe(registrar);
    porId("ir-a-venta").addEventListener("click", () => {
        porId("titulo-venta-actual").focus({ preventScroll: true });
        porId("venta-actual").scrollIntoView();
    });
    medio.addEventListener("change", actualizarTotales);
    efectivo.addEventListener("input", actualizarTotales);
    document.querySelectorAll("[data-efectivo-rapido]").forEach((boton) => {
        boton.addEventListener("click", () => {
            efectivo.value = boton.dataset.efectivoRapido;
            actualizarTotales();
        });
    });
    formVenta.addEventListener("submit", async (evento) => {
        evento.preventDefault();
        const { valido, recibido } = actualizarTotales();
        if (!valido || enviando) return;

        enviando = true;
        formVenta.inert = true;
        mostrarError("");
        actualizarTotales();
        registrar.textContent = "Registrando…";
        try {
            const respuesta = await fetch(formVenta.action, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": formVenta.elements.namedItem("__RequestVerificationToken").value
                },
                body: JSON.stringify({
                    id: raiz.dataset.ventaId,
                    clienteId: formVenta.elements.namedItem("clienteId").value || null,
                    medioPago: medio.value,
                    efectivoRecibido: recibido === null ? null : aDecimal(recibido, 2),
                    lineas: [...lineas.values()].map((linea) => ({
                        varianteId: linea.variante.id, unidadId: linea.unidad.id, cantidad: cantidadTexto(cantidadLinea(linea)),
                        precioBase: linea.variante.precio, factor: linea.unidad.factor,
                        descuentoUnitario: linea.descuentoUnitario === null ? null : aDecimal(linea.descuentoUnitario, 2),
                        descuentoSugerido: linea.volumen ? aDecimal(linea.montoSugerido, 2) : null
                    }))
                })
            });
            if (respuesta.redirected) {
                mostrarError("La sesión terminó. Vuelve a iniciar sesión en otra pestaña y reintenta el cobro.");
                return;
            }
            const datos = await respuesta.json();
            if (respuesta.ok && datos.ticket) {
                location.replace(datos.ticket);
                return;
            }
            mostrarError(datos.mensaje ?? "No se pudo registrar la venta. Inténtalo de nuevo.");
            if (respuesta.status === 409) cargarCatalogo(pagina);
        } catch {
            mostrarError("No se pudo confirmar la venta. Reintenta para recuperar el ticket si el cobro ya se registró.");
        } finally {
            enviando = false;
            formVenta.inert = false;
            registrar.textContent = "Registrar venta";
            actualizarTotales();
        }
    });

    cargarCatalogo();
})();
