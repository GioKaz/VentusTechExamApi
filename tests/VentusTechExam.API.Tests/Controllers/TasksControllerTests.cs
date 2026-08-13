using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using VentusTechExam.API.Controllers;
using VentusTechExam.Application.Tasks.Commands.CreateTask;
using VentusTechExam.Application.Tasks.Queries.GetAllTasks;
using VentusTechExam.Application.Tasks.Queries.GetTaskById;
using VentusTechExam.Application.Common.Models;

namespace VentusTechExam.API.Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<IMediator> _mockMediator;
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _mockMediator = new Mock<IMediator>();
        _controller = new TasksController(_mockMediator.Object);
    }

    [Fact]
    public async Task GetById_ShouldReturnOk_WhenTaskExists()
    {
        // Arrange
        var expectedDto = new TaskDto { Id = 1, Title = "Test" };
        _mockMediator.Setup(m => m.Send(It.IsAny<GetTaskByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedDto);

        // Act
        var result = await _controller.GetById(1, CancellationToken.None);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(expectedDto);
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedAtAction_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateTaskCommand { Title = "Test" };
        _mockMediator.Setup(m => m.Send(It.IsAny<CreateTaskCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _controller.Create(command, CancellationToken.None);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(TasksController.GetById));
        createdResult.RouteValues?["id"].Should().Be(1);
        createdResult.Value.Should().Be(1);
    }
}
