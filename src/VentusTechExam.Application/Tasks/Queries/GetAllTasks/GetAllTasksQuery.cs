using MediatR;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Domain.Enums;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Application.Tasks.Queries.GetAllTasks;

public class GetAllTasksQuery : IRequest<PaginatedList<TaskDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public TaskPriority? Priority { get; set; }
    public TaskStatus? Estatus { get; set; }
    public string? UsuarioResponsable { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
}
