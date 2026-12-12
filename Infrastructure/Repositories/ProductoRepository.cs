using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Domain.Productos;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

/// <summary>Acceso al agregado de productos y sus atributos.</summary>
public partial class ProductoRepository(DbContextOptions<ApplicationDbContext> options) : IProductoRepository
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
        var paginaProductos = consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip(checked((pagina - 1) * tamanoPagina)).Take(tamanoPagina);
        var productos = await ConRelaciones(paginaProductos).ToListAsync(cancellationToken);

        return (productos, total);
    }

    public async Task<Guid> GuardarAsync(ProductoEntrada entrada, CancellationToken cancellationToken = default)
    {
        ValidacionProducto.ValidarReferencias(entrada);
        for (var intento = 0; ; intento++)
        {
            await using var db = new ApplicationDbContext(options);
            await using var transaccion = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var producto = await ObtenerParaGuardarAsync(db, entrada.Id, cancellationToken)
                    ?? throw new InvalidOperationException("Producto no encontrado.");
                var id = await GuardarInternoAsync(db, producto, entrada, cancellationToken);
                await transaccion.CommitAsync(cancellationToken);
                return id;
            }
            catch (DbUpdateException ex) when (intento < 9 && EsColisionSku(ex))
            {
                await transaccion.RollbackAsync(cancellationToken);
            }
        }
    }

    private static async Task<Producto?> ObtenerParaGuardarAsync(ApplicationDbContext db, Guid? id, CancellationToken ct)
    {
        if (id is null)
            return new Producto();

        // Bloquea el agregado antes de leer los datos que se conservan durante la edición.
        var producto = await db.Productos.FromSqlInterpolated($"SELECT * FROM productos WHERE \"Id\" = {id} FOR UPDATE")
            .SingleOrDefaultAsync(ct);
        if (producto is null)
            return null;

        await db.Entry(producto).Collection(x => x.Categorias).LoadAsync(ct);
        await db.Entry(producto).Collection(x => x.UnidadesMedida).LoadAsync(ct);
        await db.Entry(producto).Collection(x => x.Variantes).Query().Include(x => x.Atributos).LoadAsync(ct);
        return producto;
    }

    private static async Task<Guid> GuardarInternoAsync(ApplicationDbContext db, Producto producto, ProductoEntrada entrada, CancellationToken ct)
    {
        var existentes = producto.Variantes.ToDictionary(x => x.Id);
        var idsSolicitados = entrada.Variantes.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToArray();
        if (idsSolicitados.Distinct().Count() != idsSolicitados.Length || idsSolicitados.Any(x => !existentes.ContainsKey(x)))
            throw new ProductoInvalidoException("", "Las variantes existentes deben pertenecer al producto y no repetirse.");

        producto.Nombre = entrada.Nombre;
        producto.StockMinimo = entrada.StockMinimo;
        producto.Descripcion = entrada.Descripcion;
        producto.ImagenUrl = entrada.ImagenUrl;
        producto.MarcaId = entrada.MarcaId;
        if (entrada.Id is null) db.Productos.Add(producto);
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
            variante.PrecioCompra = item.PrecioCompra;
            variante.Stock = item.Stock;
            variante.ImagenUrl = item.ImagenUrl;
            variante.FirmaAtributos = ValidacionProducto.Firma(item.Atributos);
            foreach (var atributo in item.Atributos)
                db.VarianteAtributos.Add(new VarianteAtributo { VarianteId = variante.Id, AtributoId = atributo.AtributoId, ValorAtributoId = atributo.ValorAtributoId });
        }
        await db.SaveChangesAsync(ct);
        return producto.Id;
    }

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
