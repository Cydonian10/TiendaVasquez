using TiendaVasquez.Domain.DTOs.Productos;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class ProductoDtoMapper
{
    public static ProductoListadoDto AListado(Producto producto) =>
        new(
            producto.Id,
            producto.Nombre,
            producto.Marca.Nombre,
            producto.Categorias.Select(x => x.Categoria.Nombre).OrderBy(x => x).ToList(),
            producto.UnidadesMedida.OrderByDescending(x => x.EsPrincipal).ThenBy(x => x.UnidadMedida.Nombre)
                .Select(x => new UnidadProductoDto(x.UnidadMedida.Nombre, x.FactorConversion, x.EsPrincipal)).ToList(),
            producto.Variantes.OrderBy(x => x.Sku)
                .Select(x => new VarianteProductoDto(x.Sku, x.Precio, x.Stock,
                    x.Atributos.OrderBy(a => a.Atributo.Nombre).Select(Atributo).ToList(), x.PrecioCompra, x.ImagenUrl)).ToList(),
            producto.ImagenUrl
        );

    public static DatosProductoDto ADatos(Producto producto) =>
        new(
            producto.Nombre,
            producto.Marca.Nombre,
            producto.Categorias.Select(x => x.Categoria.Nombre).OrderBy(x => x).FirstOrDefault(),
            producto.Descripcion,
            producto.UnidadesMedida.FirstOrDefault(x => x.EsPrincipal)?.UnidadMedidaId ?? Guid.Empty,
            producto.UnidadesMedida.Where(x => !x.EsPrincipal)
                .Select(x => new UnidadIngresadaDto(x.UnidadMedidaId, x.FactorConversion)).ToList(),
            producto.Variantes.Select(x => new VarianteIngresadaDto(
                x.Id, x.Precio, x.Stock, x.Atributos.Select(Atributo).ToList(), x.PrecioCompra, x.ImagenUrl)).ToList(),
            producto.StockMinimo, producto.ImagenUrl
        );

    private static AtributoProductoDto Atributo(VarianteAtributo atributo) =>
        new(atributo.Atributo.Nombre, atributo.ValorAtributo.Valor);
}
