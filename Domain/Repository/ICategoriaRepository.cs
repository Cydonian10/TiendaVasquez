using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Categorias;

namespace TiendaVasquez.Domain.Repository;

public interface ICategoriaRepository
{
    Task<(IReadOnlyList<CategoriaDto> Elementos, int Total)> ListarAsync(string? buscar, int pagina, int tamanoPagina, CancellationToken ct);
    Task<CategoriaDto?> ObtenerAsync(Guid id, CancellationToken ct);
    Task<bool> ExisteNombreAsync(string nombre, Guid? exceptoId, CancellationToken ct);
    Task<ResultadoGuardarCatalogo> GuardarAsync(Guid? id, string nombre, string? abreviacion, CancellationToken ct);
    Task<ResultadoEliminacionCategoria> EliminarAsync(Guid id, CancellationToken ct);
}
