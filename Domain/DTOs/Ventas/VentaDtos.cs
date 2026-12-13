using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.DTOs.Administracion;

namespace TiendaVasquez.Domain.DTOs.Ventas;

public record CatalogoVentaFiltroDto(string? Buscar, Guid? Categoria, Guid? Marca, int Pagina);
public record FiltroCatalogoVentaDto(Guid Id, string Nombre);
public record FiltrosVentaDto(IReadOnlyList<FiltroCatalogoVentaDto> Categorias, IReadOnlyList<FiltroCatalogoVentaDto> Marcas);
public record CatalogoVentaDto(IReadOnlyList<ProductoVentaDto> Productos, int Pagina, int Total, int TotalPaginas);
public record ProductoVentaDto(Guid Id, string Nombre, string? Imagen, string Marca,
    IReadOnlyList<string> Categorias, IReadOnlyList<UnidadVentaDto> Unidades, IReadOnlyList<VarianteVentaDto> Variantes, ConfiguracionDescuentoDto Descuento);
public record UnidadVentaDto(Guid Id, string Nombre, decimal Factor, bool Principal);
public record VarianteVentaDto(Guid Id, string Sku, string Nombre, decimal Precio, decimal Stock);
public record ClienteVentaDto(string Id, string Nombre, string? Correo);

public record RegistrarVentaDto(Guid Id, string UsuarioId, string Vendedor, MedioPago MedioPago,
    decimal? EfectivoRecibido, IReadOnlyList<LineaVentaEntradaDto> Lineas, string? ClienteId = null);
public record LineaVentaEntradaDto(Guid VarianteId, Guid UnidadId, decimal Cantidad, decimal PrecioBase, decimal Factor,
    decimal? DescuentoUnitario = null, decimal? DescuentoSugerido = null);
public record ConfiguracionDescuentoDto(decimal? Umbral, decimal? Monto);
public record DescuentoProductoDto(Guid Id, string Nombre, ConfiguracionDescuentoDto Configuracion);
public record DisponibilidadVentaDto(string Producto, VarianteVentaDto Variante, IReadOnlyList<UnidadVentaDto> Unidades, ConfiguracionDescuentoDto Descuento,
    Guid ProductoId, decimal? CostoUnitarioPrincipal);
public record PreparacionVentaDto(Venta? Venta, string? Error);
public record ResultadoVentaDto(Guid? Id, string? Error = null, bool Conflicto = false, IReadOnlyList<StockBajoDto>? NuevosStockBajo = null);

public record ResumenVentaDto(Guid Id, long Numero, DateTime FechaUtc, MedioPago MedioPago, decimal Total, string? ClienteNombre);
public record DetalleVentaDto(string Producto, string Variante, string Sku, string Unidad, decimal Cantidad,
    decimal PrecioUnitario, decimal Subtotal, TipoDescuentoVenta TipoDescuento, decimal Descuento);
public record TicketVentaDto(ResumenVentaDto Venta, string Vendedor, decimal? EfectivoRecibido,
    decimal? Vuelto, IReadOnlyList<DetalleVentaDto> Detalles);
public record HistorialVentaDto(DateOnly Fecha, IReadOnlyList<ResumenVentaDto> Ventas, int Pagina,
    int TotalPaginas, int Cantidad, decimal Importe);
