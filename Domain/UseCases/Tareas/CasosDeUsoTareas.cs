using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Tareas;

public class CrearTarea(ITareaRepository repositorio) : ICasoDeUso
{
    public Task Ejecutar(Tarea tarea, CancellationToken ct) => repositorio.CrearAsync(tarea, ct);
}

public class ListarTareas(ITareaRepositoryQuery repositorio) : ICasoDeUso
{
    public Task<List<Tarea>> Ejecutar(CancellationToken ct) => repositorio.ListarAsync(ct);
}

public class ObtenerTarea(ITareaRepositoryQuery repositorio) : ICasoDeUso
{
    public Task<Tarea?> Ejecutar(Guid id, CancellationToken ct) => repositorio.ObtenerAsync(id, ct);
}

public class ActualizarTarea(ITareaRepository repositorio) : ICasoDeUso
{
    public Task<bool> Ejecutar(Tarea tarea, CancellationToken ct) =>
        repositorio.ActualizarAsync(tarea, ct);
}

public class EliminarTarea(ITareaRepository repositorio) : ICasoDeUso
{
    public Task<bool> Ejecutar(Guid id, CancellationToken ct) => repositorio.EliminarAsync(id, ct);
}
