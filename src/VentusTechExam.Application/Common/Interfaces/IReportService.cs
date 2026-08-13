using VentusTechExam.Application.Common.Models;

namespace VentusTechExam.Application.Common.Interfaces;

public interface IReportService
{
    Task<PaginatedList<PendingTaskReport>> GetPendingTasksReportAsync(string? userName, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
