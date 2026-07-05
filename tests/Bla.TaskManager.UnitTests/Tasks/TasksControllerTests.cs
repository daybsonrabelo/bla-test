using Bla.TaskManager.Api.Controllers;
using Bla.TaskManager.Api.Contracts.Tasks;
using Bla.TaskManager.Application.Tasks;
using Bla.TaskManager.Application.Tasks.CreateTask;
using Bla.TaskManager.Application.Tasks.DeleteTask;
using Bla.TaskManager.Application.Tasks.GetTaskById;
using Bla.TaskManager.Application.Tasks.GetTasks;
using Bla.TaskManager.Application.Tasks.UpdateTask;
using Bla.TaskManager.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bla.TaskManager.UnitTests.Tasks;

public sealed class TasksControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithTasks()
    {
        var userId = Guid.NewGuid();
        var tasks = new[]
        {
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Create endpoint",
                Description = "Expose GET /api/tasks.",
                Status = "InProgress",
                DueDate = new DateTime(2026, 7, 12, 0, 0, 0, DateTimeKind.Utc),
                UserId = userId
            }
        };

        var queryService = new GetTasksQueryService(new FakeTaskRepository(tasks));
        var getByIdQueryService = new GetTaskByIdQueryService(new FakeTaskRepository(tasks));
        var controller = CreateAuthenticatedController(new FakeTaskRepository(tasks), userId);

        var actionResult = await controller.GetAll(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsAssignableFrom<IReadOnlyList<TaskDto>>(okResult.Value);
        var task = Assert.Single(payload);
        Assert.Equal("Create endpoint", task.Title);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithTask_WhenTaskExists()
    {
        var taskId = Guid.NewGuid();
        var tasks = new[]
        {
            new TaskItem
            {
                Id = taskId,
                Title = "Get one task",
                Description = "Expose GET /api/tasks/{id}.",
                Status = "Pending",
                DueDate = new DateTime(2026, 7, 15, 0, 0, 0, DateTimeKind.Utc),
                UserId = Guid.NewGuid()
            }
        };

        var repository = new FakeTaskRepository(tasks);
        var controller = CreateAuthenticatedController(repository, tasks[0].UserId);

        var actionResult = await controller.GetById(taskId, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsType<TaskDto>(okResult.Value);
        Assert.Equal(taskId, payload.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenTaskDoesNotExist()
    {
        var repository = new FakeTaskRepository([]);
        var controller = CreateAuthenticatedController(repository, Guid.NewGuid());

        var actionResult = await controller.GetById(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WhenCommandIsValid()
    {
        var repository = new FakeTaskRepository([]);
        var userId = Guid.NewGuid();
        var controller = CreateAuthenticatedController(repository, userId);
        var request = new CreateTaskRequest(
            "Controller create",
            "Create a task through the controller.",
            "Pending",
            new DateTime(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc));

        var actionResult = await controller.Create(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var payload = Assert.IsType<TaskDto>(createdResult.Value);
        Assert.Equal(nameof(TasksController.GetById), createdResult.ActionName);
        Assert.Equal("Controller create", payload.Title);
        Assert.Equal(userId, payload.UserId);
    }

    [Fact]
    public async Task Create_ReturnsValidationProblem_WhenCommandIsInvalid()
    {
        var repository = new FakeTaskRepository([]);
        var controller = CreateAuthenticatedController(repository, Guid.NewGuid());
        var request = new CreateTaskRequest(
            string.Empty,
            "Create a task through the controller.",
            "Pending",
            new DateTime(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc));

        var actionResult = await controller.Create(request, CancellationToken.None);

        Assert.IsType<ObjectResult>(actionResult.Result);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Update_ReturnsOkWithUpdatedTask_WhenTaskExists()
    {
        var repository = new FakeTaskRepository([]);
        var createService = new CreateTaskCommandService(repository);
        var createdTask = await createService.CreateAsync(new CreateTaskCommand(
            "Original title",
            "Original description.",
            "Pending",
            new DateTime(2026, 7, 23, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid()));
        var controller = CreateAuthenticatedController(repository, createdTask.UserId);

        var actionResult = await controller.Update(createdTask.Id, new UpdateTaskRequest(
            "Updated title",
            "Updated description.",
            "Done",
            new DateTime(2026, 7, 24, 0, 0, 0, DateTimeKind.Utc)), CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var payload = Assert.IsType<TaskDto>(okResult.Value);
        Assert.Equal("Updated title", payload.Title);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenTaskDoesNotExist()
    {
        var repository = new FakeTaskRepository([]);
        var controller = CreateAuthenticatedController(repository, Guid.NewGuid());

        var actionResult = await controller.Update(Guid.NewGuid(), new UpdateTaskRequest(
            "Updated title",
            "Updated description.",
            "Done",
            new DateTime(2026, 7, 24, 0, 0, 0, DateTimeKind.Utc)), CancellationToken.None);

        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenTaskExists()
    {
        var repository = new FakeTaskRepository([]);
        var createService = new CreateTaskCommandService(repository);
        var createdTask = await createService.CreateAsync(new CreateTaskCommand(
            "Delete controller task",
            "Create and delete through the controller.",
            "Pending",
            new DateTime(2026, 7, 26, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid()));
        var controller = CreateAuthenticatedController(repository, createdTask.UserId);

        var actionResult = await controller.Delete(createdTask.Id, CancellationToken.None);

        Assert.IsType<NoContentResult>(actionResult);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenTaskDoesNotExist()
    {
        var repository = new FakeTaskRepository([]);
        var controller = CreateAuthenticatedController(repository, Guid.NewGuid());

        var actionResult = await controller.Delete(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(actionResult);
    }

    [Fact]
    public async Task GetAll_ReturnsUnauthorized_WhenUserClaimIsMissing()
    {
        var controller = CreateController(new FakeTaskRepository([]));

        var actionResult = await controller.GetAll(CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(actionResult.Result);
    }

    private static TasksController CreateAuthenticatedController(FakeTaskRepository repository, Guid userId)
    {
        var controller = CreateController(repository);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString())
                ],
                "TestAuth"))
            }
        };

        return controller;
    }

    private static TasksController CreateController(FakeTaskRepository repository)
    {
        return new TasksController(
            new GetTasksQueryService(repository),
            new GetTaskByIdQueryService(repository),
            new CreateTaskCommandService(repository),
            new DeleteTaskCommandService(repository),
            new UpdateTaskCommandService(repository));
    }
}