using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TiendaVasquez.Presentation.Models;

public class CatalogoVentaFiltroModel
{
    [StringLength(150)]
    public string? Buscar { get; set; }
    public Guid? Categoria { get; set; }
    public Guid? Marca { get; set; }
    public int Pagina { get; set; } = 1;
}

public record RegistrarVentaModel(Guid Id, string? MedioPago,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? EfectivoRecibido,
    IReadOnlyList<LineaVentaModel?>? Lineas);

public record LineaVentaModel(Guid VarianteId, Guid UnidadId,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Cantidad,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal PrecioBase,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Factor);

public record OpcionCatalogoVentaModel(Guid Id, string Nombre);
public record PuntoVentaViewModel(IReadOnlyList<OpcionCatalogoVentaModel> Categorias,
    IReadOnlyList<OpcionCatalogoVentaModel> Marcas, IReadOnlyList<ResumenVentaViewModel> Recientes);
public record CatalogoVentaViewModel(IReadOnlyList<ProductoVentaViewModel> Productos, int Pagina, int Total, int TotalPaginas);
public record ProductoVentaViewModel(Guid Id, string Nombre, string? Imagen, string Marca, IReadOnlyList<string> Categorias,
    IReadOnlyList<UnidadVentaViewModel> Unidades, IReadOnlyList<VarianteVentaViewModel> Variantes);
public record UnidadVentaViewModel(Guid Id, string Nombre, string Factor, bool Principal);
public record VarianteVentaViewModel(Guid Id, string Sku, string Nombre, string Precio, string Stock);

public record ResumenVentaViewModel(Guid Id, string Numero, string Fecha, string MedioPago, string Total);
public record HistorialVentaViewModel(string Fecha, IReadOnlyList<ResumenVentaViewModel> Ventas, int Pagina,
    int TotalPaginas, int Cantidad, string Importe);
public record TicketVentaViewModel(ResumenVentaViewModel Venta, string Vendedor, string? EfectivoRecibido,
    string? Vuelto, IReadOnlyList<DetalleVentaViewModel> Detalles);
public record DetalleVentaViewModel(string Producto, string Variante, string Sku, string Unidad, string Cantidad,
    string PrecioUnitario, string Subtotal);
