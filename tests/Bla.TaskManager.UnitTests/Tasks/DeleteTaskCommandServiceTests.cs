using Bla.TaskManager.Application.Tasks.CreateTask;
using Bla.TaskManager.Application.Tasks.DeleteTask;

namespace Bla.TaskManager.UnitTests.Tasks;

public sealed class DeleteTaskCommandServiceTests
{
    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenTaskExists()
    {
        var repository = new FakeTaskRepository([]);
        var createService = new CreateTaskCommandService(repository);
        var createdTask = await createService.CreateAsync(new CreateTaskCommand(
            "Delete task",
            "Persist a task and delete it.",
            "Pending",
            new DateTime(2026, 7, 25, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid()));
        var service = new DeleteTaskCommandService(repository);

        var result = await service.DeleteAsync(createdTask.Id, createdTask.UserId);

        Assert.True(result);
        Assert.Null(await repository.GetByIdAsync(createdTask.Id, createdTask.UserId));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenTaskDoesNotExist()
    {
        var service = new DeleteTaskCommandService(new FakeTaskRepository([]));

        var result = await service.DeleteAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.False(result);
    }
}