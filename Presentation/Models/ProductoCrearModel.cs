namespace TiendaVasquez.Presentation.Models;

public record ProductoEnvioModel(string? Datos, IFormFile? Imagen);

public class ProductoCrearModel
{
    public string Nombre { get; set; } = "";
    public string Marca { get; set; } = "";
    public string? Categoria { get; set; }
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal? StockMinimo { get; set; }
    public Guid UnidadPrincipal { get; set; }
    public List<UnidadCrearModel> Unidades { get; set; } = [];
    public List<VarianteCrearModel> Variantes { get; set; } = [];
}
public class UnidadCrearModel { public Guid Id { get; set; } public decimal Factor { get; set; } }
public class VarianteCrearModel
{
    public Guid? Id { get; set; }
    public string? ImagenUrl { get; set; }
    public decimal Precio { get; set; }
    public decimal? PrecioCompra { get; set; }
    public decimal Stock { get; set; }
    public List<AtributoCrearModel> Atributos { get; set; } = [];
}
public class AtributoCrearModel { public string Nombre { get; set; } = ""; public string Valor { get; set; } = ""; }
