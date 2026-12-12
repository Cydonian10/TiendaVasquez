using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Marcas;

namespace TiendaVasquez.Domain.Repository;

public interface IMarcaRepository
{
    Task<(IReadOnlyList<MarcaDto> Elementos, int Total)> ListarAsync(string? buscar, int pagina, int tamanoPagina, CancellationToken ct);
    Task<MarcaDto?> ObtenerAsync(Guid id, CancellationToken ct);
    Task<bool> ExisteNombreAsync(string nombre, Guid? exceptoId, CancellationToken ct);
    Task<ResultadoGuardarCatalogo> GuardarAsync(Guid? id, string nombre, string? abreviacion, CancellationToken ct);
    Task<ResultadoEliminacionMarca> EliminarAsync(Guid id, CancellationToken ct);
}
