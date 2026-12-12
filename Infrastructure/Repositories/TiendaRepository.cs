using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.DTOs.Tienda;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Mappers;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class TiendaRepository(ApplicationDbContext db) : ITiendaRepository
{
    public async Task<IReadOnlyList<ArticuloDto>> CatalogoAsync(CancellationToken ct)
    {
        var ventas = await db.Set<DetalleVenta>().GroupBy(d => d.VarianteId)
            .Select(g => new { Id = g.Key, Cantidad = g.Sum(d => d.CantidadPrincipal) })
            .ToDictionaryAsync(x => x.Id, x => x.Cantidad, ct);
        var productos = await db.Productos.AsNoTracking().Where(p => p.Variantes.Any())
            .Include(p => p.Marca).Include(p => p.Categorias).ThenInclude(c => c.Categoria)
            .Include(p => p.Variantes).ThenInclude(v => v.Atributos).ThenInclude(a => a.Atributo)
            .Include(p => p.Variantes).ThenInclude(v => v.Atributos).ThenInclude(a => a.ValorAtributo)
            .AsSplitQuery().OrderBy(p => p.Nombre).ThenBy(p => p.Id).ToListAsync(ct);
        return productos.Select(p => TiendaDtoMapper.AArticulo(p, ventas)).ToList();
    }
}
