using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Domain.DTOs.Marcas;
using TiendaVasquez.Domain.Mappers;
using TiendaVasquez.Domain.Common;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class MarcaRepository(ApplicationDbContext db) : IMarcaRepository
{
    public async Task<(IReadOnlyList<MarcaDto> Elementos, int Total)> ListarAsync(string? buscar, int pagina, int tamanoPagina, CancellationToken ct)
    {
        var consulta = db.Marcas.AsNoTracking();
        if (buscar is not null) consulta = consulta.Where(x => x.Nombre.ToLower().Contains(buscar.ToLower()));
        var total = await consulta.CountAsync(ct);
        var elementos = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip(checked((pagina - 1) * tamanoPagina)).Take(tamanoPagina)
            .Select(MarcaDtoMapper.Proyeccion).ToListAsync(ct);
        return (elementos, total);
    }

    public Task<MarcaDto?> ObtenerAsync(Guid id, CancellationToken ct) =>
        db.Marcas.AsNoTracking().Where(x => x.Id == id)
            .Select(MarcaDtoMapper.Proyeccion).SingleOrDefaultAsync(ct);

    public Task<bool> ExisteNombreAsync(string nombre, Guid? exceptoId, CancellationToken ct) =>
        db.Marcas.AnyAsync(x => x.Id != exceptoId && x.Nombre.ToLower() == nombre.ToLower(), ct);

    public async Task<ResultadoGuardarCatalogo> GuardarAsync(Guid? id, string nombre, string? abreviacion, CancellationToken ct)
    {
        Marca entidad;
        if (id.HasValue)
        {
            var existente = await db.Marcas.SingleOrDefaultAsync(x => x.Id == id.Value, ct);
            if (existente is null) return ResultadoGuardarCatalogo.NoEncontrado;
            entidad = existente;
        }
        else { entidad = new Marca(); db.Marcas.Add(entidad); }
        entidad.Nombre = nombre;
        try
        {
            await db.SaveChangesAsync(ct);
            return ResultadoGuardarCatalogo.Guardado;
        }
        catch (DbUpdateException)
        {
            return ResultadoGuardarCatalogo.Error;
        }
    }

    public async Task<ResultadoEliminacionMarca> EliminarAsync(Guid id, CancellationToken ct)
    {
        var entidad = await db.Marcas.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (entidad is null) return ResultadoEliminacionMarca.NoEncontrado;
        if (await db.Productos.AnyAsync(x => x.MarcaId == id, ct)) return ResultadoEliminacionMarca.EnUso;
        db.Marcas.Remove(entidad);
        try { await db.SaveChangesAsync(ct); return ResultadoEliminacionMarca.Eliminado; }
        catch (DbUpdateException) { return ResultadoEliminacionMarca.Error; }
    }
}
