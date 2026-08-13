using MediatR;
using Microsoft.AspNetCore.Mvc;
using VentusTechExam.Application.Common.Models;
using VentusTechExam.Application.Tasks.Commands.CreateTask;
using VentusTechExam.Application.Tasks.Commands.DeleteTask;
using VentusTechExam.Application.Tasks.Commands.UpdateTask;
using VentusTechExam.Application.Tasks.Queries.GetAllTasks;
using VentusTechExam.Application.Tasks.Queries.GetTaskById;
using VentusTechExam.Domain.Enums;
using TaskStatus = VentusTechExam.Domain.Enums.TaskStatus;

namespace VentusTechExam.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<TaskDto>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] TaskPriority? priority = null,
        [FromQuery] TaskStatus? estatus = null,
        [FromQuery] string? usuario = null,
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllTasksQuery
        {
            PageNumber = page,
            PageSize = pageSize,
            Priority = priority,
            Estatus = estatus,
            UsuarioResponsable = usuario,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery { Id = id }, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateTaskCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateTaskCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(new { error = "Mismatched ID" });

        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteTaskCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}
