namespace TiendaVasquez.Domain.DTOs.Productos;

public record UnidadProductoEntrada(Guid UnidadMedidaId, decimal FactorConversion, bool EsPrincipal);
public record AtributoVarianteEntrada(Guid AtributoId, Guid ValorAtributoId);
public record VarianteEntrada(Guid? Id, decimal Precio, decimal Stock, string? ImagenUrl, IReadOnlyCollection<AtributoVarianteEntrada> Atributos, decimal? PrecioCompra = null);
public record ProductoEntrada(Guid? Id, string Nombre, string? Descripcion, string? ImagenUrl, Guid MarcaId,
    IReadOnlyCollection<Guid> Categorias, IReadOnlyCollection<UnidadProductoEntrada> Unidades,
    IReadOnlyCollection<VarianteEntrada> Variantes, decimal? StockMinimo = null);
