namespace TiendaVasquez.Domain.Entities;

public class UnidadMedida
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = "";
    public string? Abreviacion { get; set; }
}
