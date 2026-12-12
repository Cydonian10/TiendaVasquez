using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Mappers;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public partial class ProductoRepository
{
    public async Task<bool> ExisteAsync(Guid id, CancellationToken ct)
    {
        await using var db = new ApplicationDbContext(options);
        return await db.Productos.AnyAsync(x => x.Id == id, ct);
    }

    public async Task<Producto?> ObtenerAsync(Guid id, CancellationToken ct)
    {
        await using var db = new ApplicationDbContext(options);
        return await ConRelaciones(db.Productos.AsNoTracking()).SingleOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<CatalogosProductoDto> ObtenerCatalogosAsync(CancellationToken ct)
    {
        await using var db = new ApplicationDbContext(options);
        var marcas = await db.Marcas.OrderBy(x => x.Nombre).Select(MarcaDtoMapper.Proyeccion).ToListAsync(ct);
        var categorias = await db.Categorias.OrderBy(x => x.Nombre).Select(CategoriaDtoMapper.Proyeccion).ToListAsync(ct);
        var unidades = await db.UnidadesMedida.OrderBy(x => x.Nombre).Select(UnidadMedidaDtoMapper.Proyeccion).ToListAsync(ct);
        var atributos = await db.Atributos.OrderBy(x => x.Nombre)
            .Select(x => new AtributoDisponibleDto(x.Id, x.Nombre)).ToListAsync(ct);
        var valores = await db.ValoresAtributo.Select(x => new ValorDisponibleDto(x.AtributoId, x.Valor)).ToListAsync(ct);
        return new(marcas, categorias, unidades, atributos, valores);
    }

    public async Task<ProductoParaEliminarDto?> ObtenerParaEliminarAsync(Guid id, CancellationToken ct)
    {
        await using var db = new ApplicationDbContext(options);
        return await db.Productos.Where(x => x.Id == id)
            .Select(x => new ProductoParaEliminarDto(x.Id, x.Nombre, x.Variantes.Count))
            .SingleOrDefaultAsync(ct);
    }

    public async Task<ResultadoEliminarProducto> EliminarAsync(Guid id, CancellationToken ct)
    {
        await using var db = new ApplicationDbContext(options);
        var producto = await db.Productos.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (producto is null)
            return ResultadoEliminarProducto.NoEncontrado;

        db.Productos.Remove(producto);
        try
        {
            await db.SaveChangesAsync(ct);
            return ResultadoEliminarProducto.Eliminado;
        }
        catch (DbUpdateConcurrencyException)
        {
            return ResultadoEliminarProducto.NoEncontrado;
        }
        catch (DbUpdateException)
        {
            return ResultadoEliminarProducto.Error;
        }
    }

    private static IQueryable<Producto> ConRelaciones(IQueryable<Producto> productos) =>
        productos.Include(x => x.Marca)
            .Include(x => x.Categorias).ThenInclude(x => x.Categoria)
            .Include(x => x.UnidadesMedida).ThenInclude(x => x.UnidadMedida)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.Atributo)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.ValorAtributo)
            .AsSplitQuery();
}
