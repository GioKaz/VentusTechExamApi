using MediatR;
using VentusTechExam.Application.Common.Exceptions;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Exceptions;
using VentusTechExam.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace VentusTechExam.Application.Tasks.Commands.UpdateTask;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ILogger<UpdateTaskCommandHandler> _logger;

    public UpdateTaskCommandHandler(ITaskRepository taskRepository, ILogger<UpdateTaskCommandHandler> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
            throw new NotFoundException(nameof(TaskItem), request.Id);

        if (await _taskRepository.ExistsByTitleAndUserExcludingIdAsync(request.Title, task.UsuarioResponsable, task.Id, cancellationToken))
            throw new DuplicateTaskTitleException(request.Title);

        task.Update(request.Title, request.Description, request.Priority, request.FechaLimite);
        task.ChangeStatus(request.Estatus);

        _taskRepository.Update(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Task {TaskId} updated successfully", task.Id);
    }
}
