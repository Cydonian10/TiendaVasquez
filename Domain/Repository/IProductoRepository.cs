using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Repository;

public record UnidadProductoEntrada(Guid UnidadMedidaId, decimal FactorConversion, bool EsPrincipal);
public record AtributoVarianteEntrada(Guid AtributoId, Guid ValorAtributoId);
public record VarianteEntrada(Guid? Id, decimal Precio, decimal Stock, string? ImagenUrl, IReadOnlyCollection<AtributoVarianteEntrada> Atributos);
public record ProductoEntrada(Guid? Id, string Nombre, string? Descripcion, string? ImagenUrl, Guid MarcaId,
    IReadOnlyCollection<Guid> Categorias, IReadOnlyCollection<UnidadProductoEntrada> Unidades,
    IReadOnlyCollection<VarianteEntrada> Variantes);

public interface IProductoRepository
{
    Task<Guid> GuardarAsync(ProductoEntrada entrada, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Producto> Productos, int Total)> ListarAsync(
        string? buscar, int pagina, int tamanoPagina, CancellationToken cancellationToken = default);
}
