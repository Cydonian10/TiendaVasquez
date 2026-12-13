using System.Linq.Expressions;
using TiendaVasquez.Domain.DTOs.Ventas;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class VentaDtoMapper
{
    public static readonly Expression<Func<Venta, ResumenVentaDto>> ProyeccionResumen =
        venta => new ResumenVentaDto(venta.Id, venta.Numero, venta.FechaUtc, venta.MedioPago, venta.Total, venta.ClienteNombre);

    public static ClienteVentaDto ACliente(string id, string? correo, string? usuario, Persona? persona) => new(
        id, persona is null ? correo ?? usuario ?? id : $"{persona.Nombre} {persona.ApellidoPaterno} {persona.ApellidoMaterno}".Trim(),
        correo);

    public static ProductoVentaDto ACatalogo(Producto producto) => new(
        producto.Id, producto.Nombre, producto.ImagenUrl, producto.Marca.Nombre,
        producto.Categorias.Select(x => x.Categoria.Nombre).Order().ToList(),
        Unidades(producto), producto.Variantes.OrderBy(x => x.Sku).Select(AVariante).ToList(), Descuento(producto));

    public static DisponibilidadVentaDto ADisponibilidad(Variante variante) =>
        new(variante.Producto.Nombre, AVariante(variante), Unidades(variante.Producto), Descuento(variante.Producto),
            variante.ProductoId, variante.PrecioCompra);

    private static ConfiguracionDescuentoDto Descuento(Producto producto) =>
        new(producto.UmbralDescuento, producto.MontoDescuento);

    public static TicketVentaDto ATicket(Venta venta) => new(
        new(venta.Id, venta.Numero, venta.FechaUtc, venta.MedioPago, venta.Total, venta.ClienteNombre),
        venta.Vendedor, venta.EfectivoRecibido, venta.Vuelto,
        venta.Detalles.OrderBy(x => x.Linea).Select(x =>
            new DetalleVentaDto(x.Producto, x.Variante, x.Sku, x.Unidad, x.Cantidad, x.PrecioUnitario, x.Subtotal,
                x.TipoDescuento, x.Descuento)).ToList());

    private static VarianteVentaDto AVariante(Variante variante) => new(
        variante.Id, variante.Sku,
        string.Join(" · ", variante.Atributos.OrderBy(x => x.Atributo.Nombre)
            .Select(x => $"{x.Atributo.Nombre}: {x.ValorAtributo.Valor}")),
        variante.Precio, variante.Stock);

    private static List<UnidadVentaDto> Unidades(Producto producto) => producto.UnidadesMedida
        .OrderByDescending(x => x.EsPrincipal).ThenBy(x => x.UnidadMedida.Nombre)
        .Select(x => new UnidadVentaDto(x.UnidadMedidaId, x.UnidadMedida.Nombre, x.FactorConversion, x.EsPrincipal))
        .ToList();
}
