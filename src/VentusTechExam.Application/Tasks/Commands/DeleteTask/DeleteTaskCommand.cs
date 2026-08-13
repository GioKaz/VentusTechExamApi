using MediatR;

namespace VentusTechExam.Application.Tasks.Commands.DeleteTask;

public class DeleteTaskCommand : IRequest
{
    public int Id { get; set; }
}
