using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniTaskBoardApplication.Application.Core.Tasks.Command;
using MiniTaskBoardApplication.Application.Core.Tasks.Query;
using MiniTaskBoardApplication.Application.DTO.Tasks;

namespace MiniTaskBoardApplication.API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/tasks")]
    [ApiVersion("1.0")]
    [Tags("Tasks")]
    [Authorize(Roles = "User")]

    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/v1.0/tasks
        [HttpGet("GetAllTask")]
        public async Task<IActionResult> Get()
        {
            var result = await _mediator.Send(new GetAllTasksQuery());
            return Ok(result);
        }

        // POST: api/v1.0/tasks
        [HttpPost("CreateTask")]
        public async Task<IActionResult> Create([FromBody] CreateTaskCommand command)
        {
            var taskId = await _mediator.Send(command);

            return CreatedAtAction(
                nameof(GetById),
                new { id = taskId, version = "1.0" },
                taskId
            );
        }

        [HttpGet("GetTaskById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetTaskByIdQuery(id));

            if (result == null)
            {
                return NotFound(new { message = "Task not found" });
            }

            return Ok(result);
        }

        [HttpPatch("PatchTask/{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] TaskCreateDto dto)
        {
            var response = await _mediator.Send(new UpdateTaskCommand
            {
                Id = id,
                Task = dto
            });

            return Ok(response);
        }

        [HttpGet("GetSummary")]
        public async Task<IActionResult> GetSummaryBoard()
        {
            var result = await _mediator.Send(new GetSummaryBoardQuery());
            return Ok(result);
        }
    }
}
