using Bla.TaskManager.Application.Tasks.CreateTask;
using Bla.TaskManager.Application.Tasks.UpdateTask;

namespace Bla.TaskManager.UnitTests.Tasks;

public sealed class UpdateTaskCommandServiceTests
{
    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedTask_WhenTaskExists()
    {
        var repository = new FakeTaskRepository([]);
        var createService = new CreateTaskCommandService(repository);
        var createdTask = await createService.CreateAsync(new CreateTaskCommand(
            "Original title",
            "Original description.",
            "Pending",
            new DateTime(2026, 7, 21, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid()));
        var updateService = new UpdateTaskCommandService(repository);

        var result = await updateService.UpdateAsync(createdTask.Id, new UpdateTaskCommand(
            "Updated title",
            "Updated description.",
            "Done",
            new DateTime(2026, 7, 22, 0, 0, 0, DateTimeKind.Utc),
            createdTask.UserId));

        Assert.NotNull(result);
        Assert.Equal("Updated title", result.Title);
        Assert.Equal("Done", result.Status);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var service = new UpdateTaskCommandService(new FakeTaskRepository([]));

        var result = await service.UpdateAsync(Guid.NewGuid(), new UpdateTaskCommand(
            "Updated title",
            "Updated description.",
            "Done",
            new DateTime(2026, 7, 22, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid()));

        Assert.Null(result);
    }
}