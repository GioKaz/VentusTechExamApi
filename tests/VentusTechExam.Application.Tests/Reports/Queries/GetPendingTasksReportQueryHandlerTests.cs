using FluentAssertions;
using Moq;
using VentusTechExam.Application.Common.Interfaces;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Application.Reports.Queries.GetPendingTasksReport;

namespace VentusTechExam.Application.Tests.Reports.Queries;

public class GetPendingTasksReportQueryHandlerTests
{
    private readonly Mock<IReportService> _mockReportService;
    private readonly GetPendingTasksReportQueryHandler _handler;

    public GetPendingTasksReportQueryHandlerTests()
    {
        _mockReportService = new Mock<IReportService>();
        _handler = new GetPendingTasksReportQueryHandler(_mockReportService.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedList_WhenValid()
    {
        // Arrange
        var query = new GetPendingTasksReportQuery { UserName = "u1", PageNumber = 1, PageSize = 10 };
        var list = new PaginatedList<PendingTaskReport>(
            new List<PendingTaskReport>
            {
                new PendingTaskReport { Usuario = "u1", TotalPendientes = 1, TotalVencidas = 0 }
            },
            1, 1, 10);

        _mockReportService.Setup(r => r.GetPendingTasksReportAsync("u1", 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(list);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.Items.First().Usuario.Should().Be("u1");
    }
}
