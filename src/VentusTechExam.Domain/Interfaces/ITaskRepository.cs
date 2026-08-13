using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Domain.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(List<TaskItem> Items, int TotalCount)> GetFilteredTasksAsync(
        int pageNumber, 
        int pageSize, 
        TaskPriority? priority, 
        TaskStatus? estatus, 
        string? usuario, 
        DateTime? fechaInicio, 
        DateTime? fechaFin, 
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByTitleAndUserAsync(string title, string usuarioResponsable, CancellationToken cancellationToken = default);
    Task<bool> ExistsByTitleAndUserExcludingIdAsync(string title, string usuarioResponsable, int excludeId, CancellationToken cancellationToken = default);
    void Add(TaskItem task);
    void Update(TaskItem task);
    void Delete(TaskItem task);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
