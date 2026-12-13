using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.DTOs.Categorias;
using TiendaVasquez.Domain.DTOs.Marcas;
using TiendaVasquez.Domain.DTOs.UnidadesMedida;

namespace TiendaVasquez.Domain.DTOs.Productos;

public record DatosProductoDto(
    string Nombre,
    string Marca,
    string? Categoria,
    string? Descripcion,
    Guid UnidadPrincipal,
    IReadOnlyList<UnidadIngresadaDto> Unidades,
    IReadOnlyList<VarianteIngresadaDto> Variantes,
    decimal? StockMinimo = null,
    string? ImagenUrl = null
);

public record UnidadIngresadaDto(Guid Id, decimal Factor);
public record VarianteIngresadaDto(Guid? Id, decimal Precio, decimal Stock, IReadOnlyList<AtributoProductoDto> Atributos, decimal? PrecioCompra = null, string? ImagenUrl = null);
public record AtributoProductoDto(string Nombre, string Valor);

public record ProductoListadoDto(
    Guid Id,
    string Nombre,
    string Marca,
    IReadOnlyList<string> Categorias,
    IReadOnlyList<UnidadProductoDto> Unidades,
    IReadOnlyList<VarianteProductoDto> Variantes,
    string? ImagenUrl = null
);

public record UnidadProductoDto(string Nombre, decimal FactorConversion, bool EsPrincipal);
public record VarianteProductoDto(string Sku, decimal Precio, decimal Stock, IReadOnlyList<AtributoProductoDto> Atributos, decimal? PrecioCompra = null, string? ImagenUrl = null);
public record ListadoProductosDto(IReadOnlyList<ProductoListadoDto> Productos, string? Buscar, int Pagina, int TotalPaginas, int TotalProductos);
public record ProductoParaEliminarDto(Guid Id, string Nombre, int TotalVariantes);
public record AtributoDisponibleDto(Guid Id, string Nombre);
public record ValorDisponibleDto(Guid AtributoId, string Valor);
public record CatalogosProductoDto(
    IReadOnlyList<MarcaDto> Marcas,
    IReadOnlyList<CategoriaDto> Categorias,
    IReadOnlyList<UnidadMedidaDto> Unidades,
    IReadOnlyList<AtributoDisponibleDto> Atributos,
    IReadOnlyList<ValorDisponibleDto> Valores
);

public record ErrorProductoDto(string Campo, string Mensaje);
public record ResultadoGuardarProductoDto(bool Encontrado, ErrorProductoDto? Error = null,
    IReadOnlyList<StockBajoDto>? NuevosStockBajo = null, IReadOnlyList<string>? ImagenesReemplazadas = null);
public enum ResultadoEliminarProducto { Eliminado, NoEncontrado, Error }
