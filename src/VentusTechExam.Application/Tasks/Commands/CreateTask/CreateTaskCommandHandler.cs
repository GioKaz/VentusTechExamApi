using MediatR;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Exceptions;
using VentusTechExam.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace VentusTechExam.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, int>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ILogger<CreateTaskCommandHandler> _logger;

    public CreateTaskCommandHandler(ITaskRepository taskRepository, ILogger<CreateTaskCommandHandler> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task<int> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        if (await _taskRepository.ExistsByTitleAndUserAsync(request.Title, request.UsuarioResponsable, cancellationToken))
            throw new DuplicateTaskTitleException(request.Title);

        var task = new TaskItem(
            request.Title,
            request.Description,
            request.Priority,
            request.FechaLimite,
            request.UsuarioResponsable);

        _taskRepository.Add(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Task {TaskId} created successfully by user {User}", task.Id, request.UsuarioResponsable);

        return task.Id;
    }
}
