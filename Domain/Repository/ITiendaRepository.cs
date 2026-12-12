using TiendaVasquez.Domain.DTOs.Tienda;

namespace TiendaVasquez.Domain.Repository;

public interface ITiendaRepository
{
    Task<IReadOnlyList<ArticuloDto>> CatalogoAsync(CancellationToken ct);
}
