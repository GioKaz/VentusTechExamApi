using FluentValidation;

namespace VentusTechExam.Application.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(v => v.Id).GreaterThan(0);
        
        RuleFor(v => v.Title)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede exceder los 200 caracteres.");

        RuleFor(v => v.Description)
            .MaximumLength(500).WithMessage("La descripción no puede exceder los 500 caracteres.");

        // Para updates, permitiremos fechas pasadas si la tarea ya estaba guardada con esa fecha,
        // pero la regla de negocio dice "la fecha límite no puede ser menor a hoy".
        RuleFor(v => v.FechaLimite)
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("La fecha límite no puede ser menor a hoy.");
    }
}
