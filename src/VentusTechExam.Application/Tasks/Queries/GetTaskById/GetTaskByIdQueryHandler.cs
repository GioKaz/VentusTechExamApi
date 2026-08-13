using MediatR;
using VentusTechExam.Application.Common.Exceptions;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Domain.Entities;
using VentusTechExam.Domain.Interfaces;

namespace VentusTechExam.Application.Tasks.Queries.GetTaskById;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    private readonly ITaskRepository _taskRepository;

    public GetTaskByIdQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        if (task == null)
            throw new NotFoundException(nameof(TaskItem), request.Id);

        return TaskDto.FromEntity(task);
    }
}
