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
    IReadOnlyList<LineaVentaModel?>? Lineas, string? ClienteId = null);

public record LineaVentaModel(Guid VarianteId, Guid UnidadId,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Cantidad,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal PrecioBase,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Factor,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? DescuentoUnitario = null,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? DescuentoSugerido = null);

public class ConfiguracionDescuentoModel
{
    [Display(Name = "Umbral en unidades principales")]
    public string? Umbral { get; set; }

    [Display(Name = "Descuento sugerido por línea (S/)")]
    public string? Monto { get; set; }
}

public record EditarDescuentoProductoViewModel(Guid Id, string Nombre, ConfiguracionDescuentoModel Configuracion, bool Activo);

public record OpcionCatalogoVentaModel(Guid Id, string Nombre);
public record OpcionClienteVentaModel(string Id, string Etiqueta);
public record PuntoVentaViewModel(IReadOnlyList<OpcionCatalogoVentaModel> Categorias,
    IReadOnlyList<OpcionCatalogoVentaModel> Marcas, IReadOnlyList<ResumenVentaViewModel> Recientes,
    IReadOnlyList<OpcionClienteVentaModel> Clientes);
public record CatalogoVentaViewModel(IReadOnlyList<ProductoVentaViewModel> Productos, int Pagina, int Total, int TotalPaginas);
public record ProductoVentaViewModel(Guid Id, string Nombre, string? Imagen, string Marca, IReadOnlyList<string> Categorias,
    IReadOnlyList<UnidadVentaViewModel> Unidades, IReadOnlyList<VarianteVentaViewModel> Variantes, ConfiguracionDescuentoModel Descuento);
public record UnidadVentaViewModel(Guid Id, string Nombre, string Factor, bool Principal);
public record VarianteVentaViewModel(Guid Id, string Sku, string Nombre, string Precio, string Stock);

public record ResumenVentaViewModel(Guid Id, string Numero, string Fecha, string MedioPago, string Total, string? ClienteNombre);
public record HistorialVentaViewModel(string Fecha, IReadOnlyList<ResumenVentaViewModel> Ventas, int Pagina,
    int TotalPaginas, int Cantidad, string Importe);
public record TicketVentaViewModel(ResumenVentaViewModel Venta, string Vendedor, string? EfectivoRecibido,
    string? Vuelto, IReadOnlyList<DetalleVentaViewModel> Detalles, string? DescuentoTotal);
public record DetalleVentaViewModel(string Producto, string Variante, string Sku, string Unidad, string Cantidad,
    string PrecioUnitario, string Importe, string? Descuento, string? TipoDescuento);
