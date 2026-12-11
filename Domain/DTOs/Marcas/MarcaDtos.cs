namespace TiendaVasquez.Domain.DTOs.Marcas;

public record MarcaDto(Guid Id, string Nombre, string? Abreviacion = null);
public record ListadoMarcasDto(IReadOnlyList<MarcaDto> Elementos, string? Buscar, int Pagina, int TotalPaginas, int Total);
public record ErrorMarcaDto(string Campo, string Mensaje);
public record ResultadoMarcaDto(bool Encontrado, IReadOnlyList<ErrorMarcaDto> Errores)
{
    public static ResultadoMarcaDto Exito() => new(true, []);
    public static ResultadoMarcaDto NoEncontrado() => new(false, []);
}
public enum ResultadoEliminacionMarca { Eliminado, NoEncontrado, EnUso, Error }
