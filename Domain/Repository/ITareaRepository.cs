using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Repository;

public interface ITareaRepository
{
    Task CrearAsync(Tarea tarea, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(Tarea tarea, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(Guid id, CancellationToken cancellationToken);
}

public interface ITareaRepositoryQuery
{
    Task<List<Tarea>> ListarAsync(CancellationToken cancellationToken);
    Task<Tarea?> ObtenerAsync(Guid id, CancellationToken cancellationToken);
}
