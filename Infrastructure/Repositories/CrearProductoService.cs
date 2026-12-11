using Microsoft.EntityFrameworkCore;
using Npgsql;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Infrastructure.Repositories;

public class CrearProductoService(DbContextOptions<ApplicationDbContext> options)
{
    public async Task CrearAsync(ProductoCrearModel m, CancellationToken ct, Guid? productoId = null)
    {
        if (string.IsNullOrWhiteSpace(m.Nombre) || m.Nombre.Length > 150)
            throw new CampoProductoException("nombre", "Ingresa un nombre válido de hasta 150 caracteres.");
        if (!m.Nombre.Normalize(System.Text.NormalizationForm.FormD).Any(char.IsAsciiLetterOrDigit))
            throw new CampoProductoException("nombre", "El nombre debe contener letras o números para generar el SKU.");
        if (string.IsNullOrWhiteSpace(m.Marca) || m.Marca.Length > 150)
            throw new CampoProductoException("marca", "Ingresa una marca válida de hasta 150 caracteres.");
        if ((m.Categoria?.Length ?? 0) > 150)
            throw new CampoProductoException("categoria", "La categoría debe tener como máximo 150 caracteres.");
        if (m.Unidades is null || m.Variantes is null || m.Variantes.Count is < 1 or > 200 || m.Unidades.Count > 100)
            throw new ArgumentException("Revisa las unidades y las variantes ingresadas.");
        if (m.UnidadPrincipal == Guid.Empty)
            throw new CampoProductoException("principal", "Selecciona una unidad principal.");
        var unidadesVistas = new HashSet<Guid> { m.UnidadPrincipal };
        for (var i = 0; i < m.Unidades.Count; i++)
        {
            var unidad = m.Unidades[i];
            if (unidad.Id == Guid.Empty || !unidadesVistas.Add(unidad.Id))
                throw new CampoProductoException($"unidades.{i}.id", "Selecciona una unidad diferente para cada fila.");
            if (unidad.Factor <= 0 || decimal.Round(unidad.Factor, 4) != unidad.Factor)
                throw new CampoProductoException($"unidades.{i}.factor", "Ingresa un factor mayor que cero con hasta 4 decimales.");
        }
        for (var i = 0; i < m.Variantes.Count; i++)
        {
            var variante = m.Variantes[i];
            if (variante.Precio < 0 || decimal.Round(variante.Precio, 2) != variante.Precio)
                throw new CampoProductoException($"variantes.{i}.precio", "Ingresa un precio no negativo con hasta 2 decimales.");
            if (variante.Stock < 0 || decimal.Round(variante.Stock, 4) != variante.Stock)
                throw new CampoProductoException($"variantes.{i}.stock", "Ingresa un stock no negativo con hasta 4 decimales.");
            if (variante.Atributos is null || variante.Atributos.Count > 20)
                throw new ArgumentException("Revisa los atributos de las variantes.");
            for (var j = 0; j < variante.Atributos.Count; j++)
            {
                var atributo = variante.Atributos[j];
                if (string.IsNullOrWhiteSpace(atributo.Nombre) || atributo.Nombre.Length > 150)
                    throw new CampoProductoException($"atributos.{j}.nombre", "Ingresa un atributo de hasta 150 caracteres.");
                if (string.IsNullOrWhiteSpace(atributo.Valor) || atributo.Valor.Length > 150)
                    throw new CampoProductoException($"atributos.{j}.valores", "Cada valor es obligatorio y debe tener como máximo 150 caracteres.");
            }
        }
        for (var intento = 0; ; intento++)
        {
            await using var db = new ApplicationDbContext(options);
            await using var tx = await db.Database.BeginTransactionAsync(ct);
            try
            {
                var idsUnidades = m.Unidades.Select(u => u.Id).Append(m.UnidadPrincipal).ToArray();
                var existentes = await db.UnidadesMedida.Where(x => idsUnidades.Contains(x.Id)).Select(x => x.Id).ToListAsync(ct);
                if (!existentes.Contains(m.UnidadPrincipal))
                    throw new CampoProductoException("principal", "La unidad seleccionada ya no existe.");
                for (var i = 0; i < m.Unidades.Count; i++)
                    if (!existentes.Contains(m.Unidades[i].Id))
                        throw new CampoProductoException($"unidades.{i}.id", "La unidad seleccionada ya no existe.");
                var productoExistente = productoId.HasValue ? await db.Productos.AsNoTracking().Include(x => x.Categorias).Include(x => x.Variantes).SingleOrDefaultAsync(x => x.Id == productoId, ct) : null;
                if (productoId.HasValue && productoExistente is null) throw new KeyNotFoundException();
                var marcaNombre = m.Marca.Trim();
                var marca = await db.Marcas.FirstOrDefaultAsync(x => x.Nombre.ToLower() == marcaNombre.ToLower(), ct);
                if (marca is null) { marca = new Marca { Nombre = marcaNombre }; db.Marcas.Add(marca); }
                var categorias = productoExistente?.Categorias.Select(x => x.CategoriaId).ToList() ?? new List<Guid>();
                var categoriaAnterior = productoExistente is null ? null : await db.Categorias.Where(x => categorias.Contains(x.Id)).OrderBy(x => x.Nombre).Select(x => (Guid?)x.Id).FirstOrDefaultAsync(ct);
                if (categoriaAnterior.HasValue) categorias.Remove(categoriaAnterior.Value);
                if (!string.IsNullOrWhiteSpace(m.Categoria))
                {
                    var nombre = m.Categoria.Trim();
                    var categoria = await db.Categorias.FirstOrDefaultAsync(x => x.Nombre.ToLower() == nombre.ToLower(), ct);
                    if (categoria is null) { categoria = new Categoria { Nombre = nombre }; db.Categorias.Add(categoria); }
                    if (!categorias.Contains(categoria.Id)) categorias.Add(categoria.Id);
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
                    variantes.Add(new(v.Id, v.Precio, v.Stock, productoExistente?.Variantes.FirstOrDefault(x => x.Id == v.Id)?.ImagenUrl, pares));
                }
                await db.SaveChangesAsync(ct);
                var unidades = m.Unidades.Select(x => new UnidadProductoEntrada(x.Id, x.Factor, false)).Prepend(new(m.UnidadPrincipal, 1, true)).ToArray();
                var entrada = new ProductoEntrada(productoId, m.Nombre.Trim(), m.Descripcion?.Trim(), productoExistente?.ImagenUrl, marca.Id, categorias, unidades, variantes);
                ProductoRepository.Validar(entrada);
                await ProductoRepository.GuardarInternoAsync(db, entrada, ct);
                await tx.CommitAsync(ct);
                return;
            }
            catch (DbUpdateException ex) when (intento < 9 && ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_variantes_Sku" }) { await tx.RollbackAsync(ct); }
        }
    }
}

public sealed class CampoProductoException(string campo, string mensaje) : ArgumentException(mensaje)
{
    public string Campo { get; } = campo;
}
