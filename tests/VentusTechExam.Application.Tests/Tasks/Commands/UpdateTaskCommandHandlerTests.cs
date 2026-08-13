using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VentusTechExam.Application.Common.Exceptions;
using VentusTechExam.Application.Tasks.Commands.UpdateTask;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Exceptions;
using VentusTechExam.Domain.Interfaces;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Application.Tests.Tasks.Commands;

public class UpdateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly Mock<ILogger<UpdateTaskCommandHandler>> _mockLogger;
    private readonly UpdateTaskCommandHandler _handler;

    public UpdateTaskCommandHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _mockLogger = new Mock<ILogger<UpdateTaskCommandHandler>>();
        _handler = new UpdateTaskCommandHandler(_mockRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateTask_WhenValid()
    {
        // Arrange
        var command = new UpdateTaskCommand
        {
            Id = 1,
            Title = "Updated Title",
            Description = "Updated Desc",
            Priority = TaskPriority.Alta,
            FechaLimite = DateTime.UtcNow.AddDays(3),
            Estatus = TaskStatus.EnProgreso
        };

        var existingTask = new TaskItem("Title", "Desc", TaskPriority.Media, DateTime.UtcNow.AddDays(1), "user1");
        typeof(TaskItem).GetProperty("Id")?.SetValue(existingTask, 1);

        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);
        
        _mockRepo.Setup(r => r.ExistsByTitleAndUserExcludingIdAsync(command.Title, "user1", 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        existingTask.Title.Should().Be(command.Title);
        existingTask.Description.Should().Be(command.Description);
        existingTask.Priority.Should().Be(command.Priority);
        existingTask.FechaLimite.Should().Be(command.FechaLimite);
        existingTask.Estatus.Should().Be(TaskStatus.EnProgreso);

        _mockRepo.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        // Arrange
        var command = new UpdateTaskCommand { Id = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem)null!);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowDuplicateTaskTitleException_WhenTitleExists()
    {
        // Arrange
        var command = new UpdateTaskCommand { Id = 1, Title = "Duplicated Title" };
        var existingTask = new TaskItem("Title", "Desc", TaskPriority.Media, DateTime.UtcNow.AddDays(1), "user1");
        typeof(TaskItem).GetProperty("Id")?.SetValue(existingTask, 1);

        _mockRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);
            
        _mockRepo.Setup(r => r.ExistsByTitleAndUserExcludingIdAsync(command.Title, "user1", 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DuplicateTaskTitleException>();
    }
}
