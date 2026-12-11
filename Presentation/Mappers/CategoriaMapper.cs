using TiendaVasquez.Domain.DTOs.Categorias;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

public static class CategoriaMapper
{
    public static CatalogoListado AListado(ListadoCategoriasDto resultado) => new(
        "categorias", "Categorías", resultado.Elementos.Select(x => new CatalogoElemento
        { Id = x.Id, Nombre = x.Nombre, Abreviacion = x.Abreviacion }).ToList(),
        resultado.Pagina, resultado.TotalPaginas, resultado.Total, resultado.Buscar);

    public static CatalogoFormulario AFormulario(CategoriaDto item, int pagina, string? buscar) => new()
    { Id = item.Id, Nombre = item.Nombre, Abreviacion = item.Abreviacion, Pagina = pagina, Buscar = buscar };
}
