using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Repository;

public interface IProductoRepository
{
    Task<bool> ExisteAsync(Guid id, CancellationToken ct);
    Task<Producto?> ObtenerAsync(Guid id, CancellationToken ct);
    Task<CatalogosProductoDto> ObtenerCatalogosAsync(CancellationToken ct);
    Task<ProductoParaEliminarDto?> ObtenerParaEliminarAsync(Guid id, CancellationToken ct);
    Task<ResultadoEliminarProducto> EliminarAsync(Guid id, CancellationToken ct);
    Task<ResultadoGuardarProductoDto> GuardarDatosAsync(Guid? id, DatosProductoDto datos, CancellationToken ct);
    Task<Guid> GuardarAsync(ProductoEntrada entrada, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Producto> Productos, int Total)> ListarAsync(
        string? buscar, int pagina, int tamanoPagina, CancellationToken cancellationToken = default);
}
