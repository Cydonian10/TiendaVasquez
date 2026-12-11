using TiendaVasquez.Domain.UseCases.Productos;

namespace TiendaVasquez.Presentation.Models;

public record UnidadProductoViewModel(string Nombre, decimal FactorConversion, bool EsPrincipal);
public record AtributoVarianteViewModel(string Nombre, string Valor);
public record VarianteProductoViewModel(string Sku, decimal Precio, decimal Stock, IReadOnlyList<AtributoVarianteViewModel> Atributos);
public record ProductoListadoViewModel(Guid Id, string Nombre, string Marca, IReadOnlyList<string> Categorias,
    IReadOnlyList<UnidadProductoViewModel> Unidades, IReadOnlyList<VarianteProductoViewModel> Variantes);

public record ProductosListadoViewModel(IReadOnlyList<ProductoListadoViewModel> Productos,
    string? Buscar, int Pagina, int TotalPaginas, int TotalProductos)
{
    public static ProductosListadoViewModel Crear(ResultadoListadoProductos resultado) => new(
        resultado.Productos.Select(producto => new ProductoListadoViewModel(
            producto.Id, producto.Nombre, producto.Marca.Nombre,
            producto.Categorias.Select(x => x.Categoria.Nombre).OrderBy(x => x).ToList(),
            producto.UnidadesMedida.OrderByDescending(x => x.EsPrincipal).ThenBy(x => x.UnidadMedida.Nombre)
                .Select(x => new UnidadProductoViewModel(x.UnidadMedida.Nombre, x.FactorConversion, x.EsPrincipal)).ToList(),
            producto.Variantes.OrderBy(x => x.Sku).Select(x => new VarianteProductoViewModel(
                x.Sku, x.Precio, x.Stock, x.Atributos.OrderBy(a => a.Atributo.Nombre)
                    .Select(a => new AtributoVarianteViewModel(a.Atributo.Nombre, a.ValorAtributo.Valor)).ToList())).ToList()
        )).ToList(), resultado.Buscar, resultado.Pagina, resultado.TotalPaginas, resultado.TotalProductos);
}
