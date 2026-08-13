using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Enums;
using VentusTechExam.Domain.Exceptions;
using FluentAssertions;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.Domain.Tests.Entities;

public class TaskItemTests
{
    [Fact]
    public void Constructor_ShouldCreateTask_WhenValidData()
    {
        // Arrange
        var title = "Test Task";
        var description = "Description";
        var priority = TaskPriority.Media;
        var fechaLimite = DateTime.UtcNow.AddDays(1);
        var user = "testuser";

        // Act
        var task = new TaskItem(title, description, priority, fechaLimite, user);

        // Assert
        task.Title.Should().Be(title);
        task.Description.Should().Be(description);
        task.Priority.Should().Be(priority);
        task.FechaLimite.Should().Be(fechaLimite);
        task.UsuarioResponsable.Should().Be(user);
        task.Estatus.Should().Be(TaskStatus.Pendiente);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_ShouldThrowException_WhenTitleIsInvalid(string? invalidTitle)
    {
        // Arrange & Act
        Action action = () => new TaskItem(invalidTitle, "Desc", TaskPriority.Baja, DateTime.UtcNow.AddDays(1), "user");

        // Assert
        action.Should().Throw<DomainException>().WithMessage("El título es obligatorio.");
    }
    
    [Fact]
    public void Constructor_ShouldThrowException_WhenDescriptionExceeds500Chars()
    {
        // Arrange
        var longDesc = new string('a', 501);

        // Act
        Action action = () => new TaskItem("Title", longDesc, TaskPriority.Baja, DateTime.UtcNow.AddDays(1), "user");

        // Assert
        action.Should().Throw<DomainException>().WithMessage("La descripción no puede exceder los 500 caracteres.");
    }

    [Fact]
    public void Constructor_ShouldThrowException_WhenFechaLimiteIsBeforeToday()
    {
        // Arrange
        var pastDate = DateTime.UtcNow.AddDays(-2);

        // Act
        Action action = () => new TaskItem("Title", "Desc", TaskPriority.Baja, pastDate, "user");

        // Assert
        action.Should().Throw<DomainException>().WithMessage("La fecha límite no puede ser menor a hoy.");
    }

    [Fact]
    public void ChangeStatus_ToEnProgreso_ShouldSetFechaInicio()
    {
        // Arrange
        var task = new TaskItem("Title", "Desc", TaskPriority.Baja, DateTime.UtcNow.AddDays(1), "user");

        // Act
        task.ChangeStatus(TaskStatus.EnProgreso);

        // Assert
        task.Estatus.Should().Be(TaskStatus.EnProgreso);
        task.FechaInicio.Should().NotBeNull();
    }
    
    [Fact]
    public void ChangeStatus_ToTerminada_ShouldSetFechaFinalizacion()
    {
        // Arrange
        var task = new TaskItem("Title", "Desc", TaskPriority.Baja, DateTime.UtcNow.AddDays(1), "user");
        task.ChangeStatus(TaskStatus.EnProgreso);

        // Act
        task.ChangeStatus(TaskStatus.Terminada);

        // Assert
        task.Estatus.Should().Be(TaskStatus.Terminada);
        task.FechaFinalizacion.Should().NotBeNull();
    }
}
