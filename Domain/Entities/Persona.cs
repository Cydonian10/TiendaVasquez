namespace TiendaVasquez.Domain.Entities;

public class Persona
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = "";
    public string ApellidoPaterno { get; set; } = "";
    public string ApellidoMaterno { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public string Dni { get; set; } = "";
    public string UsuarioId { get; set; } = "";
}
