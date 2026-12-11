namespace TiendaVasquez.Domain.Entities;

public class ValorAtributo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AtributoId { get; set; }
    public Atributo Atributo { get; set; } = null!;
    public string Valor { get; set; } = "";
}
