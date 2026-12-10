using TiendaVasquez.Domain.Entities;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

public static class TareaMapper
{
    public static Tarea AEntidad(TareaFormulario formulario, Guid? id = null) =>
        new()
        {
            Id = id ?? Guid.NewGuid(),
            Titulo = formulario.Titulo.Trim(),
            Completada = formulario.Completada,
        };

    public static TareaFormulario AFormulario(Tarea tarea) =>
        new() { Titulo = tarea.Titulo, Completada = tarea.Completada };
}
