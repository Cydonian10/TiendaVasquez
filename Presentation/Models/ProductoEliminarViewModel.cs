namespace TiendaVasquez.Presentation.Models;

public record ProductoEliminarViewModel(Guid Id, string Nombre, int TotalVariantes, string? Buscar, int Pagina);
