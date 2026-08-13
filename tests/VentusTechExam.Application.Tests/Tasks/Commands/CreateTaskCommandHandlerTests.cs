using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using VentusTechExam.Application.Tasks.Commands.CreateTask;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Exceptions;
using VentusTechExam.Domain.Interfaces;

namespace VentusTechExam.Application.Tests.Tasks.Commands;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly Mock<ILogger<CreateTaskCommandHandler>> _mockLogger;
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _mockLogger = new Mock<ILogger<CreateTaskCommandHandler>>();
        _handler = new CreateTaskCommandHandler(_mockRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateTask_WhenValid()
    {
        // Arrange
        var command = new CreateTaskCommand
        {
            Title = "Test Title",
            Description = "Desc",
            Priority = TaskPriority.Media,
            FechaLimite = DateTime.UtcNow.AddDays(2),
            UsuarioResponsable = "user1"
        };
        _mockRepo.Setup(r => r.ExistsByTitleAndUserAsync(command.Title, command.UsuarioResponsable, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
            
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockRepo.Verify(r => r.Add(It.IsAny<TaskItem>()), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenTitleExists()
    {
        // Arrange
        var command = new CreateTaskCommand
        {
            Title = "Test Title",
            UsuarioResponsable = "user1",
            FechaLimite = DateTime.UtcNow.AddDays(1)
        };
        _mockRepo.Setup(r => r.ExistsByTitleAndUserAsync(command.Title, command.UsuarioResponsable, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
            
        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<DuplicateTaskTitleException>();
    }
}
