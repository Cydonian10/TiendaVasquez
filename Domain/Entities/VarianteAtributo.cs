namespace TiendaVasquez.Domain.Entities;

public class VarianteAtributo
{
    public Guid VarianteId { get; set; }
    public Variante Variante { get; set; } = null!;
    public Guid AtributoId { get; set; }
    public Atributo Atributo { get; set; } = null!;
    public Guid ValorAtributoId { get; set; }
    public ValorAtributo ValorAtributo { get; set; } = null!;
}
