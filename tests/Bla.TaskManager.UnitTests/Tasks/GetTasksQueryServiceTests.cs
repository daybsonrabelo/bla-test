using Bla.TaskManager.Application.Tasks.GetTasks;
using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.UnitTests.Tasks;

public sealed class GetTasksQueryServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsMappedTasks()
    {
        var userId = Guid.NewGuid();
        var tasks = new[]
        {
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Write tests",
                Description = "Add unit tests for the first query service.",
                Status = "Pending",
                DueDate = new DateTime(2026, 7, 10, 0, 0, 0, DateTimeKind.Utc),
                UserId = userId
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Other user task",
                Description = "Must not be returned for a different user.",
                Status = "Pending",
                DueDate = new DateTime(2026, 7, 11, 0, 0, 0, DateTimeKind.Utc),
                UserId = Guid.NewGuid()
            }
        };

        var service = new GetTasksQueryService(new FakeTaskRepository(tasks));

        var result = await service.GetAllAsync(userId);

        var task = Assert.Single(result);
        Assert.Equal(tasks[0].Id, task.Id);
        Assert.Equal("Write tests", task.Title);
        Assert.Equal("Pending", task.Status);
        Assert.Equal(userId, task.UserId);
    }
}