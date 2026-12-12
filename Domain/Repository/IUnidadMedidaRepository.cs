using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.UnidadesMedida;

namespace TiendaVasquez.Domain.Repository;

public interface IUnidadMedidaRepository
{
    Task<(IReadOnlyList<UnidadMedidaDto> Elementos, int Total)> ListarAsync(string? buscar, int pagina, int tamanoPagina, CancellationToken ct);
    Task<UnidadMedidaDto?> ObtenerAsync(Guid id, CancellationToken ct);
    Task<bool> ExisteNombreAsync(string nombre, Guid? exceptoId, CancellationToken ct);
    Task<ResultadoGuardarCatalogo> GuardarAsync(Guid? id, string nombre, string? abreviacion, CancellationToken ct);
    Task<ResultadoEliminacionUnidadMedida> EliminarAsync(Guid id, CancellationToken ct);
}
