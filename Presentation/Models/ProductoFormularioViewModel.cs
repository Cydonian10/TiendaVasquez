namespace TiendaVasquez.Presentation.Models;

public record OpcionProductoViewModel(Guid Id, string Nombre);
public record ValorAtributoViewModel(Guid AtributoId, string Valor);
public record ErrorCampoProductoViewModel(string Campo, string Mensaje);

public record ProductoFormularioViewModel(
    Guid? Id,
    string Datos,
    IReadOnlyList<string> Marcas,
    IReadOnlyList<string> Categorias,
    IReadOnlyList<OpcionProductoViewModel> Unidades,
    IReadOnlyList<OpcionProductoViewModel> Atributos,
    IReadOnlyList<ValorAtributoViewModel> Valores,
    ErrorCampoProductoViewModel? Error
);
