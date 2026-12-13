using System.Text.Json;
using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

internal static class ProductoMapper
{
    public static DatosProductoDto ADatos(ProductoCrearModel modelo) =>
        new(
            modelo.Nombre ?? "",
            modelo.Marca ?? "",
            modelo.Categoria,
            modelo.Descripcion,
            modelo.UnidadPrincipal,
            Convertir(modelo.Unidades, unidad => new UnidadIngresadaDto(unidad.Id, unidad.Factor),
                "Revisa las unidades y las variantes ingresadas."),
            Convertir(modelo.Variantes, variante => new VarianteIngresadaDto(
                variante.Id, variante.Precio, variante.Stock,
                Convertir(variante.Atributos, atributo => new AtributoProductoDto(atributo.Nombre ?? "", atributo.Valor ?? ""),
                    "Revisa los atributos de las variantes."), variante.PrecioCompra),
                "Revisa las unidades y las variantes ingresadas."),
            modelo.StockMinimo
        );

    public static ImagenesProductoDto AImagenes(ProductoEnvioModel envio, IFormFileCollection archivos, int variantes) =>
        new(AArchivo(envio.Imagen), Enumerable.Range(0, variantes)
            .Select(i => AArchivo(archivos.GetFile($"variantes.{i}.imagen"))).ToArray());

    private static ArchivoImagenDto? AArchivo(IFormFile? archivo) =>
        archivo is null ? null : new(archivo.Length, archivo.OpenReadStream);

    public static ProductoCrearModel AModelo(DatosProductoDto datos) =>
        new()
        {
            Nombre = datos.Nombre,
            Marca = datos.Marca,
            Categoria = datos.Categoria,
            Descripcion = datos.Descripcion,
            ImagenUrl = datos.ImagenUrl,
            UnidadPrincipal = datos.UnidadPrincipal,
            StockMinimo = datos.StockMinimo,
            Unidades = datos.Unidades.Select(x => new UnidadCrearModel { Id = x.Id, Factor = x.Factor }).ToList(),
            Variantes = datos.Variantes.Select(x => new VarianteCrearModel
            {
                Id = x.Id,
                ImagenUrl = x.ImagenUrl,
                Precio = x.Precio,
                PrecioCompra = x.PrecioCompra,
                Stock = x.Stock,
                Atributos = x.Atributos.Select(a => new AtributoCrearModel { Nombre = a.Nombre, Valor = a.Valor }).ToList()
            }).ToList()
        };

    public static ProductoFormularioViewModel AFormulario(
        CatalogosProductoDto catalogos, Guid? id, string? datos, ErrorProductoDto? error) =>
        new(
            id,
            datos ?? "",
            catalogos.Marcas.Select(x => x.Nombre).ToList(),
            catalogos.Categorias.Select(x => x.Nombre).ToList(),
            catalogos.Unidades.Select(x => new OpcionProductoViewModel(x.Id, x.Nombre)).ToList(),
            catalogos.Atributos.Select(x => new OpcionProductoViewModel(x.Id, x.Nombre)).ToList(),
            catalogos.Valores.Select(x => new ValorAtributoViewModel(x.AtributoId, x.Valor)).ToList(),
            error is null ? null : new(error.Campo, error.Mensaje)
        );

    public static ProductosListadoViewModel AListado(ListadoProductosDto listado) =>
        new(
            listado.Productos.Select(producto => new ProductoListadoViewModel(
                producto.Id, producto.Nombre, producto.Marca, producto.Categorias,
                producto.Unidades.Select(x => new UnidadProductoViewModel(x.Nombre, x.FactorConversion, x.EsPrincipal)).ToList(),
                producto.Variantes.Select(x => new VarianteProductoViewModel(
                    x.Sku, x.Precio, x.Stock,
                    x.Atributos.Select(a => new AtributoVarianteViewModel(a.Nombre, a.Valor)).ToList(), x.PrecioCompra)).ToList(),
                UrlImagen(producto.ImagenUrl) ?? producto.Variantes.Select(x => UrlImagen(x.ImagenUrl)).FirstOrDefault(x => x is not null)
            )).ToList(),
            listado.Buscar, listado.Pagina, listado.TotalPaginas, listado.TotalProductos
        );

    private static string? UrlImagen(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        var url = valor.Trim();
        if (url.StartsWith("~/", StringComparison.Ordinal))
            url = url[1..];

        if (url.StartsWith('/') && !url.StartsWith("//", StringComparison.Ordinal) && !url.Contains('\\'))
            return url;

        return Uri.TryCreate(url, UriKind.Absolute, out var externa) &&
            externa.Scheme is "http" or "https" ? externa.AbsoluteUri : null;
    }

    public static ProductoEliminarViewModel AConfirmacion(ProductoParaEliminarDto producto, string? buscar, int pagina) =>
        new(producto.Id, producto.Nombre, producto.TotalVariantes, buscar, pagina);

    private static List<TDestino> Convertir<TOrigen, TDestino>(
        IReadOnlyList<TOrigen?>? elementos, Func<TOrigen, TDestino> convertir, string mensaje)
        where TOrigen : class
    {
        if (elementos is null)
            throw new JsonException(mensaje);
        return elementos.Select(elemento => convertir(elemento ?? throw new JsonException(mensaje))).ToList();
    }
}
