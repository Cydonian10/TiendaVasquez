using TiendaVasquez.Domain.DTOs.Productos;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Infrastructure.Persistence.Seeders;

public static class CatalogoSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IProductoRepository productos, CancellationToken ct = default)
    {
        var marca = await db.Marcas.FirstOrDefaultAsync(x => x.Nombre == "Marca ejemplo", ct) ?? new Marca { Nombre = "Marca ejemplo" };
        var categoria = await db.Categorias.FirstOrDefaultAsync(x => x.Nombre == "Ropa", ct) ?? new Categoria { Nombre = "Ropa" };
        var categoriaPantalon = await db.Categorias.FirstOrDefaultAsync(x => x.Nombre == "Pantalones", ct) ?? new Categoria { Nombre = "Pantalones" };
        var unidad = await db.UnidadesMedida.FirstOrDefaultAsync(x => x.Nombre == "Unidad", ct) ?? new UnidadMedida { Nombre = "Unidad", Abreviacion = "und" };
        var caja = await db.UnidadesMedida.FirstOrDefaultAsync(x => x.Nombre == "Caja", ct) ?? new UnidadMedida { Nombre = "Caja", Abreviacion = "cja" };
        var talla = await db.Atributos.FirstOrDefaultAsync(x => x.Nombre == "Talla", ct) ?? new Atributo { Nombre = "Talla" };
        var color = await db.Atributos.FirstOrDefaultAsync(x => x.Nombre == "Color", ct) ?? new Atributo { Nombre = "Color" };
        foreach (var entidad in new object[] { marca, categoria, categoriaPantalon, unidad, caja, talla, color })
            if (db.Entry(entidad).State == EntityState.Detached) db.Add(entidad);
        await db.SaveChangesAsync(ct);

        var mediana = await ObtenerValorAsync(db, talla.Id, "M", ct);
        var grande = await ObtenerValorAsync(db, talla.Id, "L", ct);
        var azul = await ObtenerValorAsync(db, color.Id, "Azul", ct);
        await db.SaveChangesAsync(ct);
        if (await db.Productos.AnyAsync(x => x.Nombre == "Pantalón de ejemplo" && x.MarcaId == marca.Id, ct)) return;

        await productos.GuardarAsync(new ProductoEntrada(null, "Pantalón de ejemplo", "Producto de ejemplo para desarrollo", null, marca.Id,
            [categoria.Id, categoriaPantalon.Id],
            [new(unidad.Id, 1, true), new(caja.Id, 12, false)],
            [new(null, 50, 10, null, [new(talla.Id, mediana.Id), new(color.Id, azul.Id)]),
             new(null, 50, 8, null, [new(talla.Id, grande.Id), new(color.Id, azul.Id)])]), ct);
    }

    private static async Task<ValorAtributo> ObtenerValorAsync(ApplicationDbContext db, Guid atributoId, string valor, CancellationToken ct)
    {
        var existente = await db.ValoresAtributo.FirstOrDefaultAsync(x => x.AtributoId == atributoId && x.Valor == valor, ct);
        if (existente is not null) return existente;
        var nuevo = new ValorAtributo { AtributoId = atributoId, Valor = valor };
        db.ValoresAtributo.Add(nuevo);
        return nuevo;
    }
}
