using TiendaVasquez.Domain.DTOs.UnidadesMedida;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

public static class UnidadMedidaMapper
{
    public static CatalogoListado AListado(ListadoUnidadesMedidaDto resultado) => new(
        "unidades", "Unidades de medida", resultado.Elementos.Select(x => new CatalogoElemento
        { Id = x.Id, Nombre = x.Nombre, Abreviacion = x.Abreviacion }).ToList(),
        resultado.Pagina, resultado.TotalPaginas, resultado.Total, resultado.Buscar);

    public static CatalogoFormulario AFormulario(UnidadMedidaDto item, int pagina, string? buscar) => new()
    { Id = item.Id, Nombre = item.Nombre, Abreviacion = item.Abreviacion, Pagina = pagina, Buscar = buscar };
}
