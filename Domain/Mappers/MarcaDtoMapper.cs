using System.Linq.Expressions;
using TiendaVasquez.Domain.DTOs.Marcas;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class MarcaDtoMapper
{
    public static Expression<Func<Marca, MarcaDto>> Proyeccion { get; } =
        entidad => new MarcaDto(entidad.Id, entidad.Nombre);
}
