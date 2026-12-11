using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Domain.DTOs.Categorias;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class CategoriaRepository(ApplicationDbContext db) : ICategoriaRepository
{
    public async Task<(IReadOnlyList<CategoriaDto> Elementos, int Total)> ListarAsync(string? buscar, int pagina, int tamanoPagina, CancellationToken ct)
    {
        var consulta = db.Categorias.AsNoTracking();
        if (buscar is not null) consulta = consulta.Where(x => x.Nombre.ToLower().Contains(buscar.ToLower()));
        var total = await consulta.CountAsync(ct);
        var elementos = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip(checked((pagina - 1) * tamanoPagina)).Take(tamanoPagina)
            .Select(x => new CategoriaDto(x.Id, x.Nombre, null)).ToListAsync(ct);
        return (elementos, total);
    }

    public Task<CategoriaDto?> ObtenerAsync(Guid id, CancellationToken ct) =>
        db.Categorias.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new CategoriaDto(x.Id, x.Nombre, null)).SingleOrDefaultAsync(ct);

    public Task<bool> ExisteNombreAsync(string nombre, Guid? exceptoId, CancellationToken ct) =>
        db.Categorias.AnyAsync(x => x.Id != exceptoId && x.Nombre.ToLower() == nombre.ToLower(), ct);

    public async Task<bool> GuardarAsync(Guid? id, string nombre, string? abreviacion, CancellationToken ct)
    {
        Categoria entidad;
        if (id.HasValue)
        {
            var existente = await db.Categorias.SingleOrDefaultAsync(x => x.Id == id.Value, ct);
            if (existente is null) return false;
            entidad = existente;
        }
        else { entidad = new Categoria(); db.Categorias.Add(entidad); }
        entidad.Nombre = nombre;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<ResultadoEliminacionCategoria> EliminarAsync(Guid id, CancellationToken ct)
    {
        var entidad = await db.Categorias.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (entidad is null) return ResultadoEliminacionCategoria.NoEncontrado;
        if (await db.ProductoCategorias.AnyAsync(x => x.CategoriaId == id, ct)) return ResultadoEliminacionCategoria.EnUso;
        db.Categorias.Remove(entidad);
        try { await db.SaveChangesAsync(ct); return ResultadoEliminacionCategoria.Eliminado; }
        catch (DbUpdateException) { return ResultadoEliminacionCategoria.Error; }
    }
}
