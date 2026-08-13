using MediatR;
using Microsoft.AspNetCore.Mvc;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Application.Reports.Queries.GetPendingTasksReport;

namespace VentusTechExam.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("pending-tasks")]
    public async Task<ActionResult<PaginatedList<PendingTaskReport>>> GetPendingTasksReport(
        [FromQuery] string? userName,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPendingTasksReportQuery
        {
            UserName = userName,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
}
