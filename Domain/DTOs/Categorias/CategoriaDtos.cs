namespace TiendaVasquez.Domain.DTOs.Categorias;

public record CategoriaDto(Guid Id, string Nombre, string? Abreviacion = null);
public record ListadoCategoriasDto(IReadOnlyList<CategoriaDto> Elementos, string? Buscar, int Pagina, int TotalPaginas, int Total);
public record ErrorCategoriaDto(string Campo, string Mensaje);
public record ResultadoCategoriaDto(bool Encontrado, IReadOnlyList<ErrorCategoriaDto> Errores)
{
    public static ResultadoCategoriaDto Exito() => new(true, []);
    public static ResultadoCategoriaDto NoEncontrado() => new(false, []);
}
public enum ResultadoEliminacionCategoria { Eliminado, NoEncontrado, EnUso, Error }
