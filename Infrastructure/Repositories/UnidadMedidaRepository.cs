using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Domain.DTOs.UnidadesMedida;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class UnidadMedidaRepository(ApplicationDbContext db) : IUnidadMedidaRepository
{
    public async Task<(IReadOnlyList<UnidadMedidaDto> Elementos, int Total)> ListarAsync(string? buscar, int pagina, int tamanoPagina, CancellationToken ct)
    {
        var consulta = db.UnidadesMedida.AsNoTracking();
        if (buscar is not null) consulta = consulta.Where(x => x.Nombre.ToLower().Contains(buscar.ToLower()));
        var total = await consulta.CountAsync(ct);
        var elementos = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip(checked((pagina - 1) * tamanoPagina)).Take(tamanoPagina)
            .Select(x => new UnidadMedidaDto(x.Id, x.Nombre, x.Abreviacion)).ToListAsync(ct);
        return (elementos, total);
    }

    public Task<UnidadMedidaDto?> ObtenerAsync(Guid id, CancellationToken ct) =>
        db.UnidadesMedida.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new UnidadMedidaDto(x.Id, x.Nombre, x.Abreviacion)).SingleOrDefaultAsync(ct);

    public Task<bool> ExisteNombreAsync(string nombre, Guid? exceptoId, CancellationToken ct) =>
        db.UnidadesMedida.AnyAsync(x => x.Id != exceptoId && x.Nombre.ToLower() == nombre.ToLower(), ct);

    public async Task<bool> GuardarAsync(Guid? id, string nombre, string? abreviacion, CancellationToken ct)
    {
        UnidadMedida entidad;
        if (id.HasValue)
        {
            var existente = await db.UnidadesMedida.SingleOrDefaultAsync(x => x.Id == id.Value, ct);
            if (existente is null) return false;
            entidad = existente;
        }
        else { entidad = new UnidadMedida(); db.UnidadesMedida.Add(entidad); }
        entidad.Nombre = nombre;
        entidad.Abreviacion = abreviacion;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<ResultadoEliminacionUnidadMedida> EliminarAsync(Guid id, CancellationToken ct)
    {
        var entidad = await db.UnidadesMedida.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (entidad is null) return ResultadoEliminacionUnidadMedida.NoEncontrado;
        if (await db.ProductoUnidadesMedida.AnyAsync(x => x.UnidadMedidaId == id, ct)) return ResultadoEliminacionUnidadMedida.EnUso;
        db.UnidadesMedida.Remove(entidad);
        try { await db.SaveChangesAsync(ct); return ResultadoEliminacionUnidadMedida.Eliminado; }
        catch (DbUpdateException) { return ResultadoEliminacionUnidadMedida.Error; }
    }
}
