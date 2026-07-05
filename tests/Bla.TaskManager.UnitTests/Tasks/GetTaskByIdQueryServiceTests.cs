using Bla.TaskManager.Application.Tasks.GetTaskById;
using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.UnitTests.Tasks;

public sealed class GetTaskByIdQueryServiceTests
{
    [Fact]
    public async Task GetByIdAsync_ReturnsMappedTask_WhenTaskExists()
    {
        var taskId = Guid.NewGuid();
        var tasks = new[]
        {
            new TaskItem
            {
                Id = taskId,
                Title = "Review endpoint",
                Description = "Validate GET by id behavior.",
                Status = "Pending",
                DueDate = new DateTime(2026, 7, 11, 0, 0, 0, DateTimeKind.Utc),
                UserId = Guid.NewGuid()
            }
        };
        var userId = tasks[0].UserId;

        var service = new GetTaskByIdQueryService(new FakeTaskRepository(tasks));

        var result = await service.GetByIdAsync(taskId, userId);

        Assert.NotNull(result);
        Assert.Equal(taskId, result.Id);
        Assert.Equal("Review endpoint", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        var service = new GetTaskByIdQueryService(new FakeTaskRepository([]));

        var result = await service.GetByIdAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.Null(result);
    }
}