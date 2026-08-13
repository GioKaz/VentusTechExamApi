using MediatR;
using VentusTechExam.Application.Common.Exceptions;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace VentusTechExam.Application.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ILogger<DeleteTaskCommandHandler> _logger;

    public DeleteTaskCommandHandler(ITaskRepository taskRepository, ILogger<DeleteTaskCommandHandler> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
            throw new NotFoundException(nameof(TaskItem), request.Id);

        _taskRepository.Delete(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Task {TaskId} deleted successfully", task.Id);
    }
}
