using FluentValidation;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Validators;

public class TareaFormularioValidator : AbstractValidator<TareaFormulario>
{
    public TareaFormularioValidator()
    {
        RuleFor(t => t.Titulo)
            .Must(t => !string.IsNullOrWhiteSpace(t))
            .WithMessage("Escribe un título para la tarea.")
            .MaximumLength(150)
            .WithMessage("El título no puede superar los 150 caracteres.");
    }
}
