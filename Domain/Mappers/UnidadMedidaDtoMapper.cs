using System.Linq.Expressions;
using TiendaVasquez.Domain.DTOs.UnidadesMedida;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class UnidadMedidaDtoMapper
{
    public static Expression<Func<UnidadMedida, UnidadMedidaDto>> Proyeccion { get; } =
        entidad => new UnidadMedidaDto(entidad.Id, entidad.Nombre, entidad.Abreviacion);
}
