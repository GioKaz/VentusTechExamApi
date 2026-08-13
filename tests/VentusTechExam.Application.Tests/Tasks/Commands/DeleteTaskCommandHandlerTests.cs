using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VentusTechExam.Application.Common.Exceptions;
using VentusTechExam.Application.Tasks.Commands.DeleteTask;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Interfaces;

namespace VentusTechExam.Application.Tests.Tasks.Commands;

public class DeleteTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly Mock<ILogger<DeleteTaskCommandHandler>> _mockLogger;
    private readonly DeleteTaskCommandHandler _handler;

    public DeleteTaskCommandHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _mockLogger = new Mock<ILogger<DeleteTaskCommandHandler>>();
        _handler = new DeleteTaskCommandHandler(_mockRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldDeleteTask_WhenValid()
    {
        // Arrange
        var command = new DeleteTaskCommand { Id = 1 };
        var existingTask = new TaskItem("Title", "Desc", TaskPriority.Media, DateTime.UtcNow.AddDays(1), "user1");
        typeof(TaskItem).GetProperty("Id")?.SetValue(existingTask, 1);

        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRepo.Verify(r => r.Delete(existingTask), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        // Arrange
        var command = new DeleteTaskCommand { Id = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem)null!);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
