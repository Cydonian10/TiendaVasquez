using System.ComponentModel.DataAnnotations;

namespace TiendaVasquez.Models;

public class UsuarioFormulario
{
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    [Required, StringLength(100)] public string ApellidoPaterno { get; set; } = "";
    [Required, StringLength(100)] public string ApellidoMaterno { get; set; } = "";
    [Required, DataType(DataType.Date)] public DateOnly? FechaNacimiento { get; set; }
    [Required, RegularExpression(@"^[0-9]{8}$", ErrorMessage = "El DNI debe tener 8 dígitos.")] public string Dni { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required] public string Rol { get; set; } = "CLIENTE";
}
public record UsuarioFila(string Id, string Email, string Nombre, string Dni, string Rol);
public record UsuariosListado(List<UsuarioFila> Usuarios, int Pagina, int TotalPaginas, string? Buscar, string? Rol);
