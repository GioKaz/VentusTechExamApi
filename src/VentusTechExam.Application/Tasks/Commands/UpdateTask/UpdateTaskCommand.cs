using MediatR;
using VentusTechExam.Domain.Enums;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Application.Tasks.Commands.UpdateTask;

public class UpdateTaskCommand : IRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime FechaLimite { get; set; }
    public TaskStatus Estatus { get; set; }
}
