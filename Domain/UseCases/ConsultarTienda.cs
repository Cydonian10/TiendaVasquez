using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Domain.DTOs.Tienda;

namespace TiendaVasquez.Domain.UseCases;

public class ConsultarTienda(ITiendaRepository tienda) : ICasoDeUso
{
    public Task<IReadOnlyList<ArticuloDto>> Ejecutar(CancellationToken ct) => tienda.CatalogoAsync(ct);
}
