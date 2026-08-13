using MediatR;
using VentusTechExam.Domain.Enums;

namespace VentusTechExam.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommand : IRequest<int>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime FechaLimite { get; set; }
    public string UsuarioResponsable { get; set; } = string.Empty;
}
