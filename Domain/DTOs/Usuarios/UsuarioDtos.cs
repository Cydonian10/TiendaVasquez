namespace TiendaVasquez.Domain.DTOs.Usuarios;

public record DatosUsuarioDto(
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    DateOnly FechaNacimiento,
    string Dni,
    string Email,
    string Password,
    string Rol
);

public record UsuarioDetalleDto(
    string Id,
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    DateOnly? FechaNacimiento,
    string Dni,
    string Email,
    string Rol
);

public record UsuarioResumenDto(
    string Id,
    string Email,
    string Nombre,
    string Dni,
    string Rol,
    bool Activo
);

public record ResultadoListadoUsuariosDto(
    List<UsuarioResumenDto> Usuarios,
    int Pagina,
    int TotalPaginas,
    string? Buscar,
    string? Rol
);

public record ErrorUsuarioDto(string Campo, string Mensaje);

public record ResultadoUsuarioDto(bool Encontrado, IReadOnlyList<ErrorUsuarioDto> Errores)
{
    public static ResultadoUsuarioDto Exito() => new(true, []);

    public static ResultadoUsuarioDto NoEncontrado() => new(false, []);
}
