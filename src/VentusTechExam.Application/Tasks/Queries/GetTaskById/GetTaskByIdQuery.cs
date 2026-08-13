using MediatR;
using VentusTechExam.Application.Common.Models;

namespace VentusTechExam.Application.Tasks.Queries.GetTaskById;

public class GetTaskByIdQuery : IRequest<TaskDto>
{
    public int Id { get; set; }
}
