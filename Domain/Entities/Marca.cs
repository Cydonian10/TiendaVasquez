namespace TiendaVasquez.Domain.Entities;

public class Marca
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = "";
}
