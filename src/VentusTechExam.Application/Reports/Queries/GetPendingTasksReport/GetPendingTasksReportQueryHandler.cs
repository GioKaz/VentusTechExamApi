using MediatR;
using VentusTechExam.Application.Common.Interfaces;
using VentusTechExam.Application.Common.Models;

namespace VentusTechExam.Application.Reports.Queries.GetPendingTasksReport;

public class GetPendingTasksReportQueryHandler : IRequestHandler<GetPendingTasksReportQuery, PaginatedList<PendingTaskReport>>
{
    private readonly IReportService _reportService;

    public GetPendingTasksReportQueryHandler(IReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<PaginatedList<PendingTaskReport>> Handle(GetPendingTasksReportQuery request, CancellationToken cancellationToken)
    {
        return await _reportService.GetPendingTasksReportAsync(request.UserName, request.PageNumber, request.PageSize, cancellationToken);
    }
}
