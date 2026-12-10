using System.ComponentModel.DataAnnotations;

namespace TiendaVasquez.Models;

public class UsuarioFormulario
{
    [
        Required(ErrorMessage = "Escribe el nombre."),
        StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")
    ]
    public string Nombre { get; set; } = "";

    [
        Required(ErrorMessage = "Escribe el apellido paterno."),
        StringLength(100, ErrorMessage = "El apellido paterno no puede superar los 100 caracteres.")
    ]
    public string ApellidoPaterno { get; set; } = "";

    [
        Required(ErrorMessage = "Escribe el apellido materno."),
        StringLength(100, ErrorMessage = "El apellido materno no puede superar los 100 caracteres.")
    ]
    public string ApellidoMaterno { get; set; } = "";

    [Required(ErrorMessage = "Selecciona la fecha de nacimiento."), DataType(DataType.Date)]
    public DateOnly? FechaNacimiento { get; set; }

    [
        Required(ErrorMessage = "Escribe el DNI."),
        RegularExpression(@"^[0-9]{8}$", ErrorMessage = "El DNI debe tener 8 dígitos.")
    ]
    public string Dni { get; set; } = "";

    [
        Required(ErrorMessage = "Escribe el correo electrónico."),
        EmailAddress(ErrorMessage = "Escribe un correo electrónico válido.")
    ]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escribe la contraseña."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Selecciona un rol.")]
    public string Rol { get; set; } = "CLIENTE";
}

public record UsuarioFila(
    string Id,
    string Email,
    string Nombre,
    string Dni,
    string Rol,
    bool Activo
);

public record UsuariosListado(
    List<UsuarioFila> Usuarios,
    int Pagina,
    int TotalPaginas,
    string? Buscar,
    string? Rol
);
