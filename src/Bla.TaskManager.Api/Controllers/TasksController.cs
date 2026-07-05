using System.Security.Claims;
using Bla.TaskManager.Api.Contracts.Tasks;
using Bla.TaskManager.Application.Tasks;
using Bla.TaskManager.Application.Tasks.CreateTask;
using Bla.TaskManager.Application.Tasks.DeleteTask;
using Bla.TaskManager.Application.Tasks.GetTaskById;
using Bla.TaskManager.Application.Tasks.GetTasks;
using Bla.TaskManager.Application.Tasks.UpdateTask;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bla.TaskManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class TasksController : ControllerBase
{
    private readonly CreateTaskCommandService createTaskCommandService;
    private readonly DeleteTaskCommandService deleteTaskCommandService;
    private readonly GetTaskByIdQueryService getTaskByIdQueryService;
    private readonly GetTasksQueryService getTasksQueryService;
    private readonly UpdateTaskCommandService updateTaskCommandService;

    public TasksController(
        GetTasksQueryService getTasksQueryService,
        GetTaskByIdQueryService getTaskByIdQueryService,
        CreateTaskCommandService createTaskCommandService,
        DeleteTaskCommandService deleteTaskCommandService,
        UpdateTaskCommandService updateTaskCommandService)
    {
        this.getTasksQueryService = getTasksQueryService;
        this.getTaskByIdQueryService = getTaskByIdQueryService;
        this.createTaskCommandService = createTaskCommandService;
        this.deleteTaskCommandService = deleteTaskCommandService;
        this.updateTaskCommandService = updateTaskCommandService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var tasks = await getTasksQueryService.GetAllAsync(userId, cancellationToken);

        return Ok(tasks);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TaskDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var task = await getTaskByIdQueryService.GetByIdAsync(id, userId, cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new CreateTaskCommand(request.Title, request.Description, request.Status, request.DueDate, userId);
            var createdTask = await createTaskCommandService.CreateAsync(command, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(request), exception.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TaskDto>> Update(Guid id, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var command = new UpdateTaskCommand(request.Title, request.Description, request.Status, request.DueDate, userId);
            var updatedTask = await updateTaskCommandService.UpdateAsync(id, command, cancellationToken);

            if (updatedTask is null)
            {
                return NotFound();
            }

            return Ok(updatedTask);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(nameof(request), exception.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var deleted = await deleteTaskCommandService.DeleteAsync(id, userId, cancellationToken);

        return deleted ? NoContent() : NotFound();
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out userId);
    }
}