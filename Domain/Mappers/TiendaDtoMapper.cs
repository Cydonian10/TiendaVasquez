using TiendaVasquez.Domain.DTOs.Tienda;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class TiendaDtoMapper
{
    public static ArticuloDto AArticulo(Producto producto, IReadOnlyDictionary<Guid, decimal> ventas) =>
        new(producto.Id, producto.Nombre, producto.Marca.Nombre, producto.ImagenUrl, producto.Descripcion,
            producto.Categorias.Select(c => c.Categoria.Nombre).Order().ToArray(),
            producto.Variantes.OrderByDescending(v => v.Stock >= 1).ThenBy(v => v.Sku)
                .Select(v => new VarianteTiendaDto(v.Id, v.Sku, v.ImagenUrl,
                    string.Join(" · ", v.Atributos.OrderBy(a => a.Atributo.Nombre)
                        .Select(a => $"{a.Atributo.Nombre}: {a.ValorAtributo.Valor}")), v.Precio, v.Stock)).ToArray(),
            producto.Variantes.Sum(v => ventas.GetValueOrDefault(v.Id)));
}
