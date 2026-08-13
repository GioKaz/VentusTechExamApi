using Microsoft.EntityFrameworkCore;
using VentusTechExam.Application.Common.Interfaces;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Infrastructure.Persistence;

namespace VentusTechExam.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<PendingTaskReport>> GetPendingTasksReportAsync(string? userName, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _context.TaskItems.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(userName))
        {
            query = query.Where(t => t.UsuarioResponsable.Contains(userName));
        }

        var groupedQuery = query
            .GroupBy(t => t.UsuarioResponsable)
            .Select(g => new PendingTaskReport
            {
                Usuario = g.Key,
                TotalPendientes = g.Count(t => t.Estatus == Domain.Enums.TaskStatus.Pendiente),
                TotalVencidas = g.Count(t => t.Estatus != Domain.Enums.TaskStatus.Terminada && t.FechaLimite < DateTime.UtcNow)
            })
            .OrderBy(r => r.Usuario);

        var totalCount = await groupedQuery.CountAsync(cancellationToken);

        var items = await groupedQuery
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PaginatedList<PendingTaskReport>(items, totalCount, pageNumber, pageSize);
    }
}
