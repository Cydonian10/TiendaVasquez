namespace TiendaVasquez.Domain.UseCases.Usuarios;

public record DatosUsuario(
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    DateOnly FechaNacimiento,
    string Dni,
    string Email,
    string Password,
    string Rol
);

public record UsuarioDetalle(
    string Id,
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    DateOnly? FechaNacimiento,
    string Dni,
    string Email,
    string Rol
);

public record UsuarioResumen(
    string Id,
    string Email,
    string Nombre,
    string Dni,
    string Rol,
    bool Activo
);

public record ResultadoListadoUsuarios(
    List<UsuarioResumen> Usuarios,
    int Pagina,
    int TotalPaginas,
    string? Buscar,
    string? Rol
);

public record ErrorUsuario(string Campo, string Mensaje);

public record ResultadoUsuario(bool Encontrado, IReadOnlyList<ErrorUsuario> Errores)
{
    public static ResultadoUsuario Exito() => new(true, []);

    public static ResultadoUsuario NoEncontrado() => new(false, []);
}
