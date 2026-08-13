using FluentAssertions;
using Moq;
using VentusTechExam.Application.Common.Exceptions;
using VentusTechExam.Application.Tasks.Queries.GetTaskById;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Interfaces;

namespace VentusTechExam.Application.Tests.Tasks.Queries;

public class GetTaskByIdQueryHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly GetTaskByIdQueryHandler _handler;

    public GetTaskByIdQueryHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _handler = new GetTaskByIdQueryHandler(_mockRepo.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnTaskDto_WhenExists()
    {
        // Arrange
        var query = new GetTaskByIdQuery { Id = 1 };
        var existingTask = new TaskItem("Title", "Desc", TaskPriority.Media, DateTime.UtcNow.AddDays(1), "user1");
        typeof(TaskItem).GetProperty("Id")?.SetValue(existingTask, 1);

        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Title.Should().Be("Title");
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenNotExists()
    {
        // Arrange
        var query = new GetTaskByIdQuery { Id = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem)null!);

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
