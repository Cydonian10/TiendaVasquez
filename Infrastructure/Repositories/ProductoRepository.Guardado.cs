using Microsoft.EntityFrameworkCore;
using Npgsql;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Productos;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public partial class ProductoRepository
{
    public async Task<ResultadoGuardarProductoDto> GuardarDatosAsync(Guid? id, DatosProductoDto datos, CancellationToken ct)
    {
        for (var intento = 0; ; intento++)
        {
            await using var db = new ApplicationDbContext(options);
            await using var transaccion = await db.Database.BeginTransactionAsync(ct);
            try
            {
                var producto = await ObtenerParaGuardarAsync(db, id, ct);
                if (producto is null)
                    return new(false);

                var variantesAntesBajas = producto.StockMinimo is { } minimoAnterior
                    ? producto.Variantes.Where(x => x.Stock <= minimoAnterior).Select(x => x.Id).ToHashSet()
                    : [];
                var entrada = await ResolverReferenciasAsync(db, id, producto, datos, ct);
                ValidacionProducto.ValidarReferencias(entrada);
                var imagenesAnteriores = ImagenesReemplazadas(producto, datos);
                await db.SaveChangesAsync(ct);
                await GuardarInternoAsync(db, producto, entrada, ct);
                var imagenesSinUso = await FiltrarImagenesSinUsoAsync(db, imagenesAnteriores, ct);
                var nuevosStockBajo = entrada.StockMinimo is { } minimo
                    ? db.ChangeTracker.Entries<Variante>().Select(x => x.Entity)
                        .Where(x => x.ProductoId == producto.Id && x.Stock <= minimo && !variantesAntesBajas.Contains(x.Id))
                        .Select(x => new StockBajoDto(producto.Id, producto.Nombre, x.Sku, x.Stock, minimo)).ToList()
                    : [];
                await transaccion.CommitAsync(ct);
                return new(true, NuevosStockBajo: nuevosStockBajo, ImagenesReemplazadas: imagenesSinUso);
            }
            catch (DbUpdateException ex) when (intento < 9 && EsColisionSku(ex))
            {
                await transaccion.RollbackAsync(ct);
            }
            catch (DbUpdateException)
            {
                return new(true, new("", "No se pudo guardar el producto. Revisa los datos e inténtalo de nuevo."));
            }
        }
    }

    private static string[] ImagenesReemplazadas(Producto producto, DatosProductoDto datos)
    {
        var cambios = datos.Variantes.Where(x => x.Id.HasValue && x.ImagenUrl is not null)
            .ToLookup(x => x.Id!.Value);
        var reemplazadas = producto.Variantes
            .Where(x => cambios[x.Id].Any(nueva => nueva.ImagenUrl != x.ImagenUrl))
            .Select(x => x.ImagenUrl);
        if (datos.ImagenUrl is not null && datos.ImagenUrl != producto.ImagenUrl)
            reemplazadas = reemplazadas.Append(producto.ImagenUrl);

        return reemplazadas.OfType<string>().Distinct().ToArray();
    }

    private static async Task<string[]> FiltrarImagenesSinUsoAsync(
        ApplicationDbContext db, string[] urls, CancellationToken ct)
    {
        if (urls.Length == 0)
            return [];

        var enUso = await db.Productos.Where(x => x.ImagenUrl != null && urls.Contains(x.ImagenUrl))
            .Select(x => x.ImagenUrl)
            .Union(db.Set<Variante>().Where(x => x.ImagenUrl != null && urls.Contains(x.ImagenUrl))
                .Select(x => x.ImagenUrl))
            .ToListAsync(ct);

        return urls.Except(enUso.OfType<string>()).ToArray();
    }

    private static async Task<ProductoEntrada> ResolverReferenciasAsync(
        ApplicationDbContext db, Guid? id, Producto producto, DatosProductoDto datos, CancellationToken ct)
    {
        var idsSolicitados = datos.Unidades.Select(u => u.Id).Append(datos.UnidadPrincipal).ToArray();
        var existentes = await db.UnidadesMedida.Where(x => idsSolicitados.Contains(x.Id))
            .Select(x => x.Id).ToListAsync(ct);
        if (!existentes.Contains(datos.UnidadPrincipal))
            throw new ProductoInvalidoException("principal", "La unidad seleccionada ya no existe.");
        for (var i = 0; i < datos.Unidades.Count; i++)
            if (!existentes.Contains(datos.Unidades[i].Id))
                throw new ProductoInvalidoException($"unidades.{i}.id", "La unidad seleccionada ya no existe.");

        var marcaNombre = datos.Marca.Trim();
        var marca = await db.Marcas.FirstOrDefaultAsync(x => x.Nombre.ToLower() == marcaNombre.ToLower(), ct);
        if (marca is null)
        {
            marca = new Marca { Nombre = marcaNombre };
            db.Marcas.Add(marca);
        }

        var categorias = producto.Categorias.Select(x => x.CategoriaId).ToList();
        var categoriaAnterior = await db.Categorias.Where(x => categorias.Contains(x.Id))
            .OrderBy(x => x.Nombre).Select(x => (Guid?)x.Id).FirstOrDefaultAsync(ct);
        if (categoriaAnterior.HasValue)
            categorias.Remove(categoriaAnterior.Value);

        if (!string.IsNullOrWhiteSpace(datos.Categoria))
        {
            var nombre = datos.Categoria.Trim();
            var categoria = await db.Categorias.FirstOrDefaultAsync(x => x.Nombre.ToLower() == nombre.ToLower(), ct);
            if (categoria is null)
            {
                categoria = new Categoria { Nombre = nombre };
                db.Categorias.Add(categoria);
            }

            if (!categorias.Contains(categoria.Id))
                categorias.Add(categoria.Id);
        }

        var variantes = await ResolverVariantesAsync(db, producto, datos.Variantes, ct);
        var unidades = datos.Unidades.Select(x => new UnidadProductoEntrada(x.Id, x.Factor, false))
            .Prepend(new(datos.UnidadPrincipal, 1, true)).ToArray();

        return new(id, datos.Nombre.Trim(), datos.Descripcion?.Trim(), datos.ImagenUrl ?? producto.ImagenUrl,
            marca.Id, categorias, unidades, variantes, datos.StockMinimo);
    }

    private static async Task<List<VarianteEntrada>> ResolverVariantesAsync(
        ApplicationDbContext db, Producto producto, IReadOnlyList<VarianteIngresadaDto> ingresadas, CancellationToken ct)
    {
        var atributos = await db.Atributos.ToListAsync(ct);
        var valores = await db.ValoresAtributo.ToListAsync(ct);
        var variantes = new List<VarianteEntrada>();
        foreach (var variante in ingresadas)
        {
            var pares = new List<AtributoVarianteEntrada>();
            foreach (var dato in variante.Atributos)
            {
                var nombre = dato.Nombre.Trim();
                var valor = dato.Valor.Trim();
                var atributo = atributos.FirstOrDefault(x => string.Equals(x.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
                if (atributo is null)
                {
                    atributo = new Atributo { Nombre = nombre };
                    atributos.Add(atributo);
                    db.Atributos.Add(atributo);
                }

                var valorEntidad = valores.FirstOrDefault(x =>
                    x.AtributoId == atributo.Id && string.Equals(x.Valor, valor, StringComparison.OrdinalIgnoreCase));
                if (valorEntidad is null)
                {
                    valorEntidad = new ValorAtributo { AtributoId = atributo.Id, Valor = valor };
                    valores.Add(valorEntidad);
                    db.ValoresAtributo.Add(valorEntidad);
                }

                pares.Add(new(atributo.Id, valorEntidad.Id));
            }

            var imagen = variante.ImagenUrl ?? producto.Variantes.FirstOrDefault(x => x.Id == variante.Id)?.ImagenUrl;
            variantes.Add(new(variante.Id, variante.Precio, variante.Stock, imagen, pares, variante.PrecioCompra));
        }

        return variantes;
    }

    private static bool EsColisionSku(DbUpdateException ex) =>
        ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_variantes_Sku"
        };
}
