using System.ComponentModel.DataAnnotations;

namespace TiendaVasquez.Presentation.Models;

public class CatalogoElemento
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Abreviacion { get; set; }
}
public record CatalogoListado(string Tipo, string Titulo, IReadOnlyList<CatalogoElemento> Elementos, int Pagina, int TotalPaginas, int TotalRegistros, string? Buscar);
public class CatalogoFormulario
{
    public Guid? Id { get; set; }
    public int Pagina { get; set; } = 1;
    public string? Buscar { get; set; }
    [Required(ErrorMessage = "Ingresa un nombre.")]
    [StringLength(150, ErrorMessage = "El nombre debe tener como máximo 150 caracteres.")]
    public string? Nombre { get; set; }
    [StringLength(20, ErrorMessage = "La abreviación debe tener como máximo 20 caracteres.")]
    public string? Abreviacion { get; set; }
}
