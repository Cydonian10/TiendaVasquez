using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Ventas;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Ventas;

public class RegistrarVenta(IVentaRepository repositorio, TimeProvider reloj, IAlertasStock alertas) : ICasoDeUso
{
    private const decimal MaximoImporte = 9999999999999999.99m;
    private const decimal MaximaCantidad = 99999999999999.9999m;

    public async Task<ResultadoVentaDto> Ejecutar(RegistrarVentaDto entrada, CancellationToken ct)
    {
        if (entrada.Id == Guid.Empty || string.IsNullOrWhiteSpace(entrada.UsuarioId) ||
            entrada.Lineas.Count is < 1 or > 100)
            return new ResultadoVentaDto(null, "Agrega entre 1 y 100 líneas para registrar la venta.");

        if (entrada.Lineas.Any(x => x.VarianteId == Guid.Empty || x.UnidadId == Guid.Empty ||
            x.Cantidad <= 0 || x.Cantidad > MaximaCantidad || decimal.Round(x.Cantidad, 4) != x.Cantidad) ||
            entrada.Lineas.DistinctBy(x => (x.VarianteId, x.UnidadId)).Count() != entrada.Lineas.Count)
            return new ResultadoVentaDto(null, "Revisa las cantidades y las presentaciones de la venta.");

        if (!Enum.IsDefined(entrada.MedioPago))
            return new ResultadoVentaDto(null, "Selecciona un medio de pago válido.");

        if (entrada.MedioPago == MedioPago.Efectivo)
        {
            if (entrada.EfectivoRecibido is not { } importe || importe < 0 || importe > MaximoImporte ||
                decimal.Round(importe, 2) != importe)
                return new ResultadoVentaDto(null, "Ingresa un monto recibido válido con hasta dos decimales.");
        }
        else if (entrada.EfectivoRecibido.HasValue)
        {
            return new ResultadoVentaDto(null, "El monto recibido solo se indica para pagos en efectivo.");
        }

        var resultado = await repositorio.RegistrarAsync(entrada,
            (disponibles, cliente) => Preparar(entrada, disponibles, cliente), ct);
        if (resultado.NuevosStockBajo is { Count: > 0 } variantes)
            await alertas.PublicarAsync(variantes);

        return resultado;
    }

    private PreparacionVentaDto Preparar(RegistrarVentaDto entrada,
        IReadOnlyDictionary<Guid, DisponibilidadVentaDto> disponibles, ClienteVentaDto? cliente)
    {
        if (entrada.ClienteId is not null && cliente is null)
            return new(null, "El cliente seleccionado ya no está disponible. Elige otro o deja el campo vacío.");

        var venta = new Venta
        {
            Id = entrada.Id,
            FechaUtc = reloj.GetUtcNow().UtcDateTime,
            UsuarioId = entrada.UsuarioId,
            Vendedor = entrada.Vendedor,
            ClienteId = cliente?.Id,
            ClienteNombre = cliente?.Nombre,
            MedioPago = entrada.MedioPago,
            EfectivoRecibido = entrada.EfectivoRecibido,
        };
        var consumos = new Dictionary<Guid, decimal>();
        foreach (var linea in entrada.Lineas)
        {
            if (!disponibles.TryGetValue(linea.VarianteId, out var disponible))
                return new(null, "Una variante ya no está disponible. Retírala de la venta.");

            var variante = disponible.Variante;
            var unidad = disponible.Unidades.FirstOrDefault(x => x.Id == linea.UnidadId);
            if (unidad is null || unidad.Factor != linea.Factor || variante.Precio != linea.PrecioBase)
                return new(null, $"Cambió el precio o la presentación de {variante.Sku}. Retira esa línea y vuelve a agregarla.");

            var consumo = linea.Cantidad * unidad.Factor;
            var acumulado = consumos.GetValueOrDefault(variante.Id) + consumo;
            if (acumulado > variante.Stock)
                return new(null, $"Stock insuficiente para {disponible.Producto} ({variante.Sku}). Quedan {variante.Stock:0.####} unidades principales.");
            if (decimal.Round(consumo, 4) != consumo)
                return new(null, $"Ajusta la cantidad de {unidad.Nombre} para {variante.Sku}. La conversión debe admitir hasta cuatro decimales.");
            consumos[variante.Id] = acumulado;

            var precio = CalcularImporte(variante.Precio, unidad.Factor);
            if (precio is null)
                return new(null, "El precio de una presentación supera el importe permitido.");

            var subtotal = CalcularImporte(precio.Value, linea.Cantidad);
            if (subtotal is null)
                return new(null, "La venta supera el importe permitido.");

            venta.Detalles.Add(new DetalleVenta
            {
                Linea = venta.Detalles.Count + 1,
                VarianteId = variante.Id,
                ProductoId = disponible.ProductoId,
                CostoUnitarioPrincipal = disponible.CostoUnitarioPrincipal,
                UnidadMedidaId = unidad.Id,
                Producto = disponible.Producto,
                Variante = variante.Nombre,
                Sku = variante.Sku,
                Unidad = unidad.Nombre,
                Factor = unidad.Factor,
                Cantidad = linea.Cantidad,
                CantidadPrincipal = consumo,
                PrecioUnitario = precio.Value,
                Subtotal = subtotal.Value,
            });
        }

        foreach (var (detalle, linea) in venta.Detalles.Zip(entrada.Lineas))
        {
            if (linea.DescuentoUnitario is { } manual)
            {
                if (linea.DescuentoSugerido.HasValue || manual <= 0 || manual > detalle.PrecioUnitario ||
                    decimal.Round(manual, 2) != manual)
                    return new(null, $"Revisa el descuento por unidad de {detalle.Sku}.");

                detalle.TipoDescuento = TipoDescuentoVenta.Manual;
                detalle.Descuento = CalcularImporte(manual, detalle.Cantidad)!.Value;
            }
            else if (linea.DescuentoSugerido is { } sugerido)
            {
                var configuracion = disponibles[detalle.VarianteId].Descuento;
                if (configuracion.Umbral is not { } umbral || configuracion.Monto != sugerido ||
                    consumos[detalle.VarianteId] < umbral || sugerido > detalle.Subtotal)
                    return new(null, $"El descuento sugerido de {detalle.Sku} ya no aplica. Revisa la configuración o quita el descuento.");

                detalle.TipoDescuento = TipoDescuentoVenta.Volumen;
                detalle.Descuento = sugerido;
            }

            venta.Total += detalle.Subtotal - detalle.Descuento;
            if (venta.Total > MaximoImporte)
                return new(null, "La venta supera el importe permitido.");
        }

        if (entrada.EfectivoRecibido is { } recibido)
        {
            if (recibido < venta.Total)
                return new(null, "El efectivo recibido debe cubrir el importe total.");
            venta.Vuelto = recibido - venta.Total;
        }

        return new(venta, null);
    }

    private static decimal? CalcularImporte(decimal precio, decimal cantidad)
    {
        if (cantidad > 1 && precio > (MaximoImporte + 1) / cantidad)
            return null;

        var importe = decimal.Round(precio * cantidad, 2, MidpointRounding.AwayFromZero);
        return importe <= MaximoImporte ? importe : null;
    }
}
