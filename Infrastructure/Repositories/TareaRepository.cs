using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class TareaRepository(ApplicationDbContext db) : ITareaRepository, ITareaRepositoryQuery
{
    public Task<List<Tarea>> ListarAsync(CancellationToken ct) =>
        db.Tareas.AsNoTracking().OrderBy(t => t.Titulo).ThenBy(t => t.Id).ToListAsync(ct);

    public Task<Tarea?> ObtenerAsync(Guid id, CancellationToken ct) =>
        db.Tareas.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task CrearAsync(Tarea tarea, CancellationToken ct)
    {
        db.Tareas.Add(tarea);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> ActualizarAsync(Tarea tarea, CancellationToken ct)
    {
        var existente = await db.Tareas.FindAsync([tarea.Id], ct);
        if (existente is null)
            return false;
        existente.Titulo = tarea.Titulo;
        existente.Completada = tarea.Completada;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> EliminarAsync(Guid id, CancellationToken ct)
    {
        var existente = await db.Tareas.FindAsync([id], ct);
        if (existente is null)
            return false;
        db.Tareas.Remove(existente);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
