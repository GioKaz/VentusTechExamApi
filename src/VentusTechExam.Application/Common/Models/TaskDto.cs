using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Application.Common.Models;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
    public DateTime FechaLimite { get; set; }
    public TaskStatus Estatus { get; set; }
    public string UsuarioResponsable { get; set; } = string.Empty;

    public static TaskDto FromEntity(TaskItem task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            FechaCreacion = task.FechaCreacion,
            FechaInicio = task.FechaInicio,
            FechaFinalizacion = task.FechaFinalizacion,
            FechaLimite = task.FechaLimite,
            Estatus = task.Estatus,
            UsuarioResponsable = task.UsuarioResponsable
        };
    }
}
