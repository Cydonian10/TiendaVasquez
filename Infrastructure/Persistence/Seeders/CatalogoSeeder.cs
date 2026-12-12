using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Infrastructure.Persistence.Seeders;

public static class CatalogoSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IProductoRepository productos, CancellationToken ct = default)
    {
        if (await db.Productos.AnyAsync(ct)) return;

        var unidad = await ObtenerUnidad(db, "Unidad", "und", ct);
        var caja = await ObtenerUnidad(db, "Caja", "cja", ct);
        await db.SaveChangesAsync(ct);

        DatosProductoDto[] ejemplos =
        [
            new("Electrodo E6013", "Vásquez", "Soldadura", null, unidad.Id, [new(caja.Id, 50)],
                [Variante("2.5 mm", 1.20m), Variante("3.2 mm", 1.60m)]),
            new("Perno hexagonal galvanizado", "Vásquez", "Pernos y fijaciones", null, unidad.Id, [new(caja.Id, 12)],
                [Variante("M8 × 40 mm", 1.50m), Variante("M10 × 50 mm", 2.50m)]),
            new("Disco de corte para metal", "Vásquez", "Discos de corte", null, unidad.Id, [new(caja.Id, 10)],
                [Variante("115 mm", 5.90m), Variante("180 mm", 9.90m)]),
            new("Taladro inalámbrico", "Vásquez", "Herramientas", null, unidad.Id, [],
                [new(null, 249, 8, [new("Voltaje", "18 V")])])
        ];
        foreach (var ejemplo in ejemplos)
        {
            var resultado = await productos.GuardarDatosAsync(null, ejemplo, ct);
            if (resultado.Error is { } error)
                throw new InvalidOperationException(error.Mensaje);
        }
    }

    private static VarianteIngresadaDto Variante(string medida, decimal precio) =>
        new(null, precio, 100, [new("Medida", medida)]);

    private static async Task<UnidadMedida> ObtenerUnidad(ApplicationDbContext db, string nombre, string abreviacion, CancellationToken ct)
    {
        var existente = await db.UnidadesMedida.FirstOrDefaultAsync(x => x.Nombre == nombre, ct);
        if (existente is not null) return existente;

        return db.UnidadesMedida.Add(new UnidadMedida { Nombre = nombre, Abreviacion = abreviacion }).Entity;
    }
}
