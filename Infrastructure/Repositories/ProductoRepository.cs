using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

/// <summary>Acceso al agregado de productos y sus atributos.</summary>
public class ProductoRepository(DbContextOptions<ApplicationDbContext> options) : IProductoRepository
{
    private const string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public async Task<(IReadOnlyList<Producto> Productos, int Total)> ListarAsync(
        string? buscar, int pagina, int tamanoPagina, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pagina, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(tamanoPagina, 1);

        await using var db = new ApplicationDbContext(options);
        var consulta = db.Productos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(buscar))
            consulta = consulta.Where(x => x.Nombre.ToLower().Contains(buscar.Trim().ToLower()));

        var total = await consulta.CountAsync(cancellationToken);
        var productos = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip(checked((pagina - 1) * tamanoPagina)).Take(tamanoPagina)
            .Include(x => x.Marca)
            .Include(x => x.Categorias).ThenInclude(x => x.Categoria)
            .Include(x => x.UnidadesMedida).ThenInclude(x => x.UnidadMedida)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.Atributo)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.ValorAtributo)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return (productos, total);
    }

    public async Task<Guid> GuardarAsync(ProductoEntrada entrada, CancellationToken cancellationToken = default)
    {
        Validar(entrada);
        for (var intento = 0; ; intento++)
        {
            await using var db = new ApplicationDbContext(options);
            await using var transaccion = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var id = await GuardarInternoAsync(db, entrada, cancellationToken);
                await transaccion.CommitAsync(cancellationToken);
                return id;
            }
            catch (DbUpdateException ex) when (intento < 9 && ex.InnerException is PostgresException
                { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_variantes_Sku" })
            {
                await transaccion.RollbackAsync(cancellationToken);
            }
        }
    }

    internal static async Task<Guid> GuardarInternoAsync(ApplicationDbContext db, ProductoEntrada entrada, CancellationToken ct)
    {
        Producto producto;
        if (entrada.Id is { } id)
        {
            // Serializa todas las modificaciones de un mismo agregado, incluso las de sus hijos.
            producto = await db.Productos.FromSqlInterpolated($"SELECT * FROM productos WHERE \"Id\" = {id} FOR UPDATE")
                .SingleOrDefaultAsync(ct) ?? throw new InvalidOperationException("Producto no encontrado.");
            await db.Entry(producto).Collection(x => x.Categorias).LoadAsync(ct);
            await db.Entry(producto).Collection(x => x.UnidadesMedida).LoadAsync(ct);
            await db.Entry(producto).Collection(x => x.Variantes).Query().Include(x => x.Atributos).LoadAsync(ct);
        }
        else
        {
            producto = new Producto();
            db.Productos.Add(producto);
        }

        var existentes = producto.Variantes.ToDictionary(x => x.Id);
        var idsSolicitados = entrada.Variantes.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToArray();
        if (idsSolicitados.Distinct().Count() != idsSolicitados.Length || idsSolicitados.Any(x => !existentes.ContainsKey(x)))
            throw new ArgumentException("Las variantes existentes deben pertenecer al producto y no repetirse.");

        producto.Nombre = entrada.Nombre;
        producto.Descripcion = entrada.Descripcion;
        producto.ImagenUrl = entrada.ImagenUrl;
        producto.MarcaId = entrada.MarcaId;
        db.ProductoCategorias.RemoveRange(producto.Categorias);
        db.ProductoUnidadesMedida.RemoveRange(producto.UnidadesMedida);
        db.Variantes.RemoveRange(producto.Variantes.Where(x => !idsSolicitados.Contains(x.Id)));
        // Libera las firmas anteriores antes de intercambiarlas entre variantes.
        foreach (var variante in producto.Variantes.Where(x => idsSolicitados.Contains(x.Id)))
        {
            variante.FirmaAtributos = $"temporal:{variante.Id:D}";
            db.VarianteAtributos.RemoveRange(variante.Atributos);
        }
        if (entrada.Id.HasValue) await db.SaveChangesAsync(ct);

        foreach (var categoria in entrada.Categorias)
            db.ProductoCategorias.Add(new ProductoCategoria { ProductoId = producto.Id, CategoriaId = categoria });
        foreach (var unidad in entrada.Unidades)
            db.ProductoUnidadesMedida.Add(new ProductoUnidadMedida { ProductoId = producto.Id, UnidadMedidaId = unidad.UnidadMedidaId, FactorConversion = unidad.FactorConversion, EsPrincipal = unidad.EsPrincipal });
        foreach (var item in entrada.Variantes)
        {
            var variante = item.Id is { } varianteId ? existentes[varianteId] : new Variante { ProductoId = producto.Id, Sku = GenerarSku(entrada.Nombre) };
            if (!item.Id.HasValue) db.Variantes.Add(variante);
            variante.Precio = item.Precio;
            variante.Stock = item.Stock;
            variante.ImagenUrl = item.ImagenUrl;
            variante.FirmaAtributos = Firma(item.Atributos);
            foreach (var atributo in item.Atributos)
                db.VarianteAtributos.Add(new VarianteAtributo { VarianteId = variante.Id, AtributoId = atributo.AtributoId, ValorAtributoId = atributo.ValorAtributoId });
        }
        await db.SaveChangesAsync(ct);
        return producto.Id;
    }

    internal static void Validar(ProductoEntrada entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada.Nombre)) throw new ArgumentException("El nombre es obligatorio.");
        if (entrada.Unidades.Count(x => x.EsPrincipal) != 1 || entrada.Unidades.Any(x => x.FactorConversion <= 0 || (x.EsPrincipal && x.FactorConversion != 1)) || entrada.Unidades.Select(x => x.UnidadMedidaId).Distinct().Count() != entrada.Unidades.Count)
            throw new ArgumentException("Se requiere una sola unidad principal con factor 1 y factores positivos, sin unidades repetidas.");
        if (entrada.Variantes.Count == 0 || entrada.Variantes.Any(x => x.Precio < 0 || x.Stock < 0))
            throw new ArgumentException("Se requiere al menos una variante con precio y stock no negativos.");
        if (entrada.Categorias.Distinct().Count() != entrada.Categorias.Count || entrada.Variantes.Any(x => x.Atributos.Select(a => a.AtributoId).Distinct().Count() != x.Atributos.Count))
            throw new ArgumentException("No se pueden repetir categorías ni atributos de una variante.");
        if (entrada.Variantes.Select(x => Firma(x.Atributos)).Distinct(StringComparer.Ordinal).Count() != entrada.Variantes.Count)
            throw new ArgumentException("Las variantes no pueden tener la misma combinación de atributos.");
    }

    private static string Firma(IEnumerable<AtributoVarianteEntrada> atributos) => string.Join(";", atributos
        .OrderBy(x => x.AtributoId).Select(x => $"{x.AtributoId:D}:{x.ValorAtributoId:D}"));

    private static string GenerarSku(string nombre)
    {
        var normalizado = nombre.Normalize(NormalizationForm.FormD);
        var prefijo = new string(normalizado.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .Select(char.ToUpperInvariant).Where(char.IsAsciiLetterOrDigit).ToArray());
        if (prefijo.Length == 0) throw new ArgumentException("El nombre debe contener letras o números para generar el SKU.");
        Span<char> sufijo = stackalloc char[6];
        for (var i = 0; i < sufijo.Length; i++) sufijo[i] = Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)];
        return $"{prefijo}-{new string(sufijo)}";
    }
}
