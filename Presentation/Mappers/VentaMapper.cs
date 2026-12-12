using System.Globalization;
using TiendaVasquez.Domain.DTOs.Ventas;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.UseCases.Ventas;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

internal static class VentaMapper
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

    public static RegistrarVentaDto AEntrada(RegistrarVentaModel modelo, string usuarioId, string vendedor) => new(
        modelo.Id, usuarioId, vendedor, modelo.MedioPago switch
        {
            "efectivo" => MedioPago.Efectivo, "yape" => MedioPago.Yape, "plin" => MedioPago.Plin, _ => 0,
        }, modelo.EfectivoRecibido, modelo.Lineas?.OfType<LineaVentaModel>()
            .Select(x => new LineaVentaEntradaDto(x.VarianteId, x.UnidadId, x.Cantidad, x.PrecioBase, x.Factor)).ToList() ?? []);

    public static CatalogoVentaFiltroDto AFiltro(CatalogoVentaFiltroModel modelo) =>
        new(modelo.Buscar, modelo.Categoria, modelo.Marca, modelo.Pagina);

    public static PuntoVentaViewModel APuntoDeVenta(FiltrosVentaDto filtros, IReadOnlyList<ResumenVentaDto> recientes) => new(
        filtros.Categorias.Select(x => new OpcionCatalogoVentaModel(x.Id, x.Nombre)).ToList(),
        filtros.Marcas.Select(x => new OpcionCatalogoVentaModel(x.Id, x.Nombre)).ToList(),
        recientes.Select(AResumen).ToList());

    public static CatalogoVentaViewModel ACatalogo(CatalogoVentaDto catalogo) => new(
        catalogo.Productos.Select(x => new ProductoVentaViewModel(x.Id, x.Nombre, x.Imagen, x.Marca, x.Categorias,
            x.Unidades.Select(u => new UnidadVentaViewModel(u.Id, u.Nombre, DecimalParaJson(u.Factor), u.Principal)).ToList(),
            x.Variantes.Select(v => new VarianteVentaViewModel(v.Id, v.Sku, v.Nombre, DecimalParaJson(v.Precio),
                DecimalParaJson(v.Stock))).ToList())).ToList(),
        catalogo.Pagina, catalogo.Total, catalogo.TotalPaginas);

    public static HistorialVentaViewModel AHistorial(HistorialVentaDto historial) => new(
        historial.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), historial.Ventas.Select(AResumen).ToList(),
        historial.Pagina, historial.TotalPaginas, historial.Cantidad, Soles(historial.Importe));

    public static TicketVentaViewModel ATicket(TicketVentaDto ticket) => new(
        AResumen(ticket.Venta), ticket.Vendedor,
        ticket.EfectivoRecibido is { } efectivo ? Soles(efectivo) : null,
        ticket.Vuelto is { } vuelto ? Soles(vuelto) : null,
        ticket.Detalles.Select(x => new DetalleVentaViewModel(x.Producto, x.Variante, x.Sku, x.Unidad,
            x.Cantidad.ToString("0.####", Cultura), Soles(x.PrecioUnitario), Soles(x.Subtotal))).ToList());

    private static ResumenVentaViewModel AResumen(ResumenVentaDto venta) => new(
        venta.Id, $"V-{venta.Numero:D6}", ConsultarVentas.HoraLocal(venta.FechaUtc).ToString("dd/MM/yyyy · HH:mm", Cultura),
        venta.MedioPago.ToString(), Soles(venta.Total));

    private static string Soles(decimal importe) => $"S/ {importe.ToString("N2", Cultura)}";

    private static string DecimalParaJson(decimal valor) => valor.ToString("0.####", CultureInfo.InvariantCulture);
}
