using MediatR;
using VentusTechExam.Application.Common.Models;

namespace VentusTechExam.Application.Reports.Queries.GetPendingTasksReport;

public class GetPendingTasksReportQuery : IRequest<PaginatedList<PendingTaskReport>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? UserName { get; set; }
}
