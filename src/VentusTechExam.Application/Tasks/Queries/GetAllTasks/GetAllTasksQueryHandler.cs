using MediatR;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Domain.Interfaces;

namespace VentusTechExam.Application.Tasks.Queries.GetAllTasks;

public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, PaginatedList<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetAllTasksQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<PaginatedList<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var result = await _taskRepository.GetFilteredTasksAsync(
            request.PageNumber,
            request.PageSize,
            request.Priority,
            request.Estatus,
            request.UsuarioResponsable,
            request.FechaInicio,
            request.FechaFin,
            cancellationToken);

        var dtos = result.Items.Select(TaskDto.FromEntity).ToList();

        return new PaginatedList<TaskDto>(dtos, result.TotalCount, request.PageNumber, request.PageSize);
    }
}
