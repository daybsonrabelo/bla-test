using Bla.TaskManager.Application.Tasks.CreateTask;

namespace Bla.TaskManager.UnitTests.Tasks;

public sealed class CreateTaskCommandServiceTests
{
    [Fact]
    public async Task CreateAsync_ReturnsCreatedTask_WhenCommandIsValid()
    {
        var repository = new FakeTaskRepository([]);
        var service = new CreateTaskCommandService(repository);
        var command = new CreateTaskCommand(
            "Create task",
            "Persist a new task through the repository.",
            "Pending",
            new DateTime(2026, 7, 16, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid());

        var result = await service.CreateAsync(command);

        Assert.Equal("Create task", result.Title);
        Assert.NotEqual(Guid.Empty, result.Id);
        var storedTask = await repository.GetByIdAsync(result.Id, command.UserId);
        Assert.NotNull(storedTask);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenTitleIsMissing()
    {
        var repository = new FakeTaskRepository([]);
        var service = new CreateTaskCommandService(repository);
        var command = new CreateTaskCommand(
            " ",
            "Persist a new task through the repository.",
            "Pending",
            new DateTime(2026, 7, 16, 0, 0, 0, DateTimeKind.Utc),
            Guid.NewGuid());

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(command));
    }
}