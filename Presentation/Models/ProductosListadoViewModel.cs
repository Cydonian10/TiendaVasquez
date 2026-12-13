namespace TiendaVasquez.Presentation.Models;

public record UnidadProductoViewModel(string Nombre, decimal FactorConversion, bool EsPrincipal);
public record AtributoVarianteViewModel(string Nombre, string Valor);
public record VarianteProductoViewModel(string Sku, decimal Precio, decimal Stock, IReadOnlyList<AtributoVarianteViewModel> Atributos, decimal? PrecioCompra = null);
public record ProductoListadoViewModel(Guid Id, string Nombre, string Marca, IReadOnlyList<string> Categorias,
    IReadOnlyList<UnidadProductoViewModel> Unidades, IReadOnlyList<VarianteProductoViewModel> Variantes, string? ImagenUrl = null);

public record ProductosListadoViewModel(IReadOnlyList<ProductoListadoViewModel> Productos,
    string? Buscar, int Pagina, int TotalPaginas, int TotalProductos);
