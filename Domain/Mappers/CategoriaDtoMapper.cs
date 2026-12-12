using System.Linq.Expressions;
using TiendaVasquez.Domain.DTOs.Categorias;
using TiendaVasquez.Domain.Entities;

namespace TiendaVasquez.Domain.Mappers;

internal static class CategoriaDtoMapper
{
    public static Expression<Func<Categoria, CategoriaDto>> Proyeccion { get; } =
        entidad => new CategoriaDto(entidad.Id, entidad.Nombre);
}
