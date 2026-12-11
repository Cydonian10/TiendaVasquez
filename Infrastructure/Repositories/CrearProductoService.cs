using Microsoft.EntityFrameworkCore;
using Npgsql;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Infrastructure.Repositories;

public class CrearProductoService(DbContextOptions<ApplicationDbContext> options)
{
    public async Task CrearAsync(ProductoCrearModel m, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(m.Nombre) || string.IsNullOrWhiteSpace(m.Marca) || m.Nombre.Length > 150 || m.Marca.Length > 150 || (m.Categoria?.Length ?? 0) > 150)
            throw new ArgumentException("Ingresa un nombre y una marca válidos (máximo 150 caracteres).");
        if (m.Unidades is null || m.Variantes is null || m.Variantes.Count is < 1 or > 200 || m.Unidades.Count > 100 || m.Variantes.Any(v => v.Atributos is null || v.Atributos.Count > 20 || v.Precio < 0 || v.Stock < 0 || decimal.Round(v.Precio, 2) != v.Precio || decimal.Round(v.Stock, 4) != v.Stock))
            throw new ArgumentException("Revisa las variantes, los precios y el stock.");
        if (m.Variantes.SelectMany(v => v.Atributos).Any(a => string.IsNullOrWhiteSpace(a.Nombre) || string.IsNullOrWhiteSpace(a.Valor) || a.Nombre.Length > 150 || a.Valor.Length > 150))
            throw new ArgumentException("Los atributos y sus valores son obligatorios y deben tener como máximo 150 caracteres.");
        if (m.UnidadPrincipal == Guid.Empty || m.Unidades.Any(u => u.Id == Guid.Empty || u.Factor <= 0 || decimal.Round(u.Factor, 4) != u.Factor) || m.Unidades.Select(u => u.Id).Append(m.UnidadPrincipal).Distinct().Count() != m.Unidades.Count + 1)
            throw new ArgumentException("Selecciona una unidad principal y unidades secundarias diferentes con factores positivos.");
        for (var intento = 0; ; intento++)
        {
            await using var db = new ApplicationDbContext(options);
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            try
            {
                var idsUnidades = m.Unidades.Select(u => u.Id).Append(m.UnidadPrincipal).ToArray();
                if (await db.UnidadesMedida.CountAsync(x => idsUnidades.Contains(x.Id), ct) != idsUnidades.Length)
                    throw new ArgumentException("Una unidad seleccionada ya no existe.");
                var marcaNombre = m.Marca.Trim();
                var marca = await db.Marcas.FirstOrDefaultAsync(x => x.Nombre.ToLower() == marcaNombre.ToLower(), ct);
                if (marca is null) { marca = new Marca { Nombre = marcaNombre }; db.Marcas.Add(marca); }
                var categorias = new List<Guid>();
                if (!string.IsNullOrWhiteSpace(m.Categoria))
                {
                    var nombre = m.Categoria.Trim();
                    var categoria = await db.Categorias.FirstOrDefaultAsync(x => x.Nombre.ToLower() == nombre.ToLower(), ct);
                    if (categoria is null) { categoria = new Categoria { Nombre = nombre }; db.Categorias.Add(categoria); }
                    categorias.Add(categoria.Id);
                }
                var atributos = await db.Atributos.ToListAsync(ct);
                var valores = await db.ValoresAtributo.ToListAsync(ct);
                var variantes = new List<VarianteEntrada>();
                foreach (var v in m.Variantes)
                {
                    var pares = new List<AtributoVarianteEntrada>();
                    foreach (var a in v.Atributos)
                    {
                        var nombre = a.Nombre.Trim(); var valor = a.Valor.Trim();
                        var atributo = atributos.FirstOrDefault(x => string.Equals(x.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
                        if (atributo is null) { atributo = new Atributo { Nombre = nombre }; atributos.Add(atributo); db.Atributos.Add(atributo); }
                        var valorEntidad = valores.FirstOrDefault(x => x.AtributoId == atributo.Id && string.Equals(x.Valor, valor, StringComparison.OrdinalIgnoreCase));
                        if (valorEntidad is null) { valorEntidad = new ValorAtributo { AtributoId = atributo.Id, Valor = valor }; valores.Add(valorEntidad); db.ValoresAtributo.Add(valorEntidad); }
                        pares.Add(new(atributo.Id, valorEntidad.Id));
                    }
                    variantes.Add(new(null, v.Precio, v.Stock, null, pares));
                }
                await db.SaveChangesAsync(ct);
                var unidades = m.Unidades.Select(x => new UnidadProductoEntrada(x.Id, x.Factor, false)).Prepend(new(m.UnidadPrincipal, 1, true)).ToArray();
                var entrada = new ProductoEntrada(null, m.Nombre.Trim(), m.Descripcion?.Trim(), null, marca.Id, categorias, unidades, variantes);
                ProductoRepository.Validar(entrada);
                await ProductoRepository.GuardarInternoAsync(db, entrada, ct);
                await tx.CommitAsync(ct);
                return;
            }
            catch (DbUpdateException ex) when (intento < 9 && ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_variantes_Sku" }) { await tx.RollbackAsync(ct); }
        }
    }
}
