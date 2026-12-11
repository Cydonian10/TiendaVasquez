namespace TiendaVasquez.Domain.DTOs.UnidadesMedida;

public record UnidadMedidaDto(Guid Id, string Nombre, string? Abreviacion = null);
public record ListadoUnidadesMedidaDto(IReadOnlyList<UnidadMedidaDto> Elementos, string? Buscar, int Pagina, int TotalPaginas, int Total);
public record ErrorUnidadMedidaDto(string Campo, string Mensaje);
public record ResultadoUnidadMedidaDto(bool Encontrado, IReadOnlyList<ErrorUnidadMedidaDto> Errores)
{
    public static ResultadoUnidadMedidaDto Exito() => new(true, []);
    public static ResultadoUnidadMedidaDto NoEncontrado() => new(false, []);
}
public enum ResultadoEliminacionUnidadMedida { Eliminado, NoEncontrado, EnUso, Error }
