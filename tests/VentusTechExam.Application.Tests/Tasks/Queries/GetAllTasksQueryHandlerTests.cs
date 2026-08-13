using FluentAssertions;
using Moq;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Application.Tasks.Queries.GetAllTasks;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Interfaces;

namespace VentusTechExam.Application.Tests.Tasks.Queries;

public class GetAllTasksQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly GetAllTasksQueryHandler _handler;

    public GetAllTasksQueryHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _handler = new GetAllTasksQueryHandler(_mockRepo.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnPaginatedList_WhenValid()
    {
        // Arrange
        var query = new GetAllTasksQuery { PageNumber = 1, PageSize = 10 };
        var tasks = new List<TaskItem>
        {
            new TaskItem("T1", "D1", TaskPriority.Media, DateTime.UtcNow.AddDays(1), "u1")
        };
        
        _mockRepo.Setup(r => r.GetFilteredTasksAsync(query.PageNumber, query.PageSize, query.Priority, query.Estatus, query.UsuarioResponsable, query.FechaInicio, query.FechaFin, It.IsAny<CancellationToken>()))
            .ReturnsAsync((tasks, 1));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.Items.First().Title.Should().Be("T1");
    }
}
