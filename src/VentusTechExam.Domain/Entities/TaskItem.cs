using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Exceptions;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Domain.Entities;

public class TaskItem
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaInicio { get; private set; }
    public DateTime? FechaFinalizacion { get; private set; }
    public DateTime FechaLimite { get; private set; }
    public TaskStatus Estatus { get; private set; }
    public string UsuarioResponsable { get; private set; } = string.Empty;

    // Parameterless constructor for EF Core
    private TaskItem() { }

    public TaskItem(string title, string? description, TaskPriority priority, DateTime fechaLimite, string usuarioResponsable)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("El título es obligatorio.");

        if (description?.Length > 500)
            throw new DomainException("La descripción no puede exceder los 500 caracteres.");

        if (fechaLimite.Date < DateTime.UtcNow.Date)
            throw new DomainException("La fecha límite no puede ser menor a hoy.");

        Title = title;
        Description = description;
        Priority = priority;
        FechaLimite = fechaLimite;
        UsuarioResponsable = usuarioResponsable;
        
        FechaCreacion = DateTime.UtcNow;
        Estatus = TaskStatus.Pendiente;
    }

    public void Update(string title, string? description, TaskPriority priority, DateTime fechaLimite)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("El título es obligatorio.");
            
        if (description?.Length > 500)
            throw new DomainException("La descripción no puede exceder los 500 caracteres.");

        Title = title;
        Description = description;
        Priority = priority;
        FechaLimite = fechaLimite;
    }

    public void ChangeStatus(TaskStatus newStatus)
    {
        if (Estatus == newStatus) return;

        switch (newStatus)
        {
            case TaskStatus.Pendiente:
                Estatus = TaskStatus.Pendiente;
                FechaInicio = null;
                FechaFinalizacion = null;
                break;
            case TaskStatus.EnProgreso:
                Estatus = TaskStatus.EnProgreso;
                FechaInicio = FechaInicio ?? DateTime.UtcNow;
                FechaFinalizacion = null;
                break;
            case TaskStatus.Terminada:
                Estatus = TaskStatus.Terminada;
                FechaInicio = FechaInicio ?? DateTime.UtcNow;
                FechaFinalizacion = DateTime.UtcNow;
                break;
        }
    }
}
