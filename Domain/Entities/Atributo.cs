namespace TiendaVasquez.Domain.Entities;

public class Atributo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = "";
}
