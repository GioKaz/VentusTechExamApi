using Microsoft.EntityFrameworkCore;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Interfaces;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Infrastructure.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<(List<TaskItem> Items, int TotalCount)> GetFilteredTasksAsync(
        int pageNumber, 
        int pageSize, 
        TaskPriority? priority, 
        TaskStatus? estatus, 
        string? usuario, 
        DateTime? fechaInicio, 
        DateTime? fechaFin, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.TaskItems.AsNoTracking().AsQueryable();

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        if (estatus.HasValue)
            query = query.Where(t => t.Estatus == estatus.Value);

        if (!string.IsNullOrWhiteSpace(usuario))
            query = query.Where(t => t.UsuarioResponsable.Contains(usuario));

        if (fechaInicio.HasValue)
            query = query.Where(t => t.FechaLimite >= fechaInicio.Value);

        if (fechaFin.HasValue)
            query = query.Where(t => t.FechaLimite <= fechaFin.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.FechaCreacion)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> ExistsByTitleAndUserAsync(string title, string usuarioResponsable, CancellationToken cancellationToken = default)
    {
        return await _context.TaskItems.AnyAsync(t => t.Title == title && t.UsuarioResponsable == usuarioResponsable, cancellationToken);
    }

    public async Task<bool> ExistsByTitleAndUserExcludingIdAsync(string title, string usuarioResponsable, int excludeId, CancellationToken cancellationToken = default)
    {
        return await _context.TaskItems.AnyAsync(t => t.Title == title && t.UsuarioResponsable == usuarioResponsable && t.Id != excludeId, cancellationToken);
    }

    public void Add(TaskItem task)
    {
        _context.TaskItems.Add(task);
    }

    public void Update(TaskItem task)
    {
        _context.TaskItems.Update(task);
    }

    public void Delete(TaskItem task)
    {
        _context.TaskItems.Remove(task);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
