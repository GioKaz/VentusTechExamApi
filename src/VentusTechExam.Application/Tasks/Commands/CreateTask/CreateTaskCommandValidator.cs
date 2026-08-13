using FluentValidation;

namespace VentusTechExam.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(v => v.Title)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede exceder los 200 caracteres.");

        RuleFor(v => v.Description)
            .MaximumLength(500).WithMessage("La descripción no puede exceder los 500 caracteres.");

        RuleFor(v => v.FechaLimite)
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("La fecha límite no puede ser menor a hoy.");
            
        RuleFor(v => v.UsuarioResponsable)
            .NotEmpty().WithMessage("El usuario responsable es obligatorio.");
    }
}
