using TiendaVasquez.Domain.DTOs.Marcas;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

public static class MarcaMapper
{
    public static CatalogoListado AListado(ListadoMarcasDto resultado) => new(
        "marcas", "Marcas", resultado.Elementos.Select(x => new CatalogoElemento
        { Id = x.Id, Nombre = x.Nombre, Abreviacion = x.Abreviacion }).ToList(),
        resultado.Pagina, resultado.TotalPaginas, resultado.Total, resultado.Buscar);

    public static CatalogoFormulario AFormulario(MarcaDto item, int pagina, string? buscar) => new()
    { Id = item.Id, Nombre = item.Nombre, Abreviacion = item.Abreviacion, Pagina = pagina, Buscar = buscar };
}
