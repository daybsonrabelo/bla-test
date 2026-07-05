using Bla.TaskManager.Domain.Entities;
using Bla.TaskManager.Infrastructure.Persistence;
using Bla.TaskManager.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Bla.TaskManager.UnitTests.Repositories;

public sealed class TaskRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsOnlyUserTasks_OrderedByDueDate()
    {
        await using var dbContext = CreateDbContext();
        var userId = Guid.NewGuid();

        dbContext.Tasks.AddRange(
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Second",
                Description = "Second due",
                Status = "Planned",
                DueDate = new DateTime(2026, 7, 20, 9, 0, 0, DateTimeKind.Utc),
                UserId = userId
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "Other user",
                Description = "Should not be returned",
                Status = "Planned",
                DueDate = new DateTime(2026, 7, 10, 9, 0, 0, DateTimeKind.Utc),
                UserId = Guid.NewGuid()
            },
            new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = "First",
                Description = "First due",
                Status = "InProgress",
                DueDate = new DateTime(2026, 7, 15, 9, 0, 0, DateTimeKind.Utc),
                UserId = userId
            });

        await dbContext.SaveChangesAsync();

        var repository = new TaskRepository(dbContext);

        var result = await repository.GetAllAsync(userId);

        Assert.Equal(2, result.Count);
        Assert.Equal("First", result[0].Title);
        Assert.Equal("Second", result[1].Title);
    }

    [Fact]
    public async Task AddAsync_PersistsTask()
    {
        await using var dbContext = CreateDbContext();
        var repository = new TaskRepository(dbContext);
        var userId = Guid.NewGuid();

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "New task",
            Description = "Persist me",
            Status = "Planned",
            DueDate = new DateTime(2026, 8, 1, 12, 0, 0, DateTimeKind.Utc),
            UserId = userId
        };

        var created = await repository.AddAsync(task);

        Assert.Equal(task.Id, created.Id);

        var fromDatabase = await dbContext.Tasks.SingleAsync(storedTask => storedTask.Id == task.Id);
        Assert.Equal("New task", fromDatabase.Title);
        Assert.Equal(userId, fromDatabase.UserId);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedTask_WhenTaskBelongsToUser()
    {
        await using var dbContext = CreateDbContext();
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        dbContext.Tasks.Add(new TaskItem
        {
            Id = taskId,
            Title = "Old",
            Description = "Old desc",
            Status = "Planned",
            DueDate = new DateTime(2026, 7, 10, 12, 0, 0, DateTimeKind.Utc),
            UserId = userId
        });

        await dbContext.SaveChangesAsync();

        var repository = new TaskRepository(dbContext);

        var updated = await repository.UpdateAsync(new TaskItem
        {
            Id = taskId,
            Title = "Updated",
            Description = "Updated desc",
            Status = "Done",
            DueDate = new DateTime(2026, 7, 11, 12, 0, 0, DateTimeKind.Utc),
            UserId = userId
        });

        Assert.NotNull(updated);
        Assert.Equal("Updated", updated.Title);

        var fromDatabase = await dbContext.Tasks.SingleAsync(task => task.Id == taskId);
        Assert.Equal("Done", fromDatabase.Status);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenTaskDoesNotBelongToUser()
    {
        await using var dbContext = CreateDbContext();
        var taskId = Guid.NewGuid();

        dbContext.Tasks.Add(new TaskItem
        {
            Id = taskId,
            Title = "Original",
            Description = "Original desc",
            Status = "Planned",
            DueDate = new DateTime(2026, 7, 10, 12, 0, 0, DateTimeKind.Utc),
            UserId = Guid.NewGuid()
        });

        await dbContext.SaveChangesAsync();

        var repository = new TaskRepository(dbContext);

        var result = await repository.UpdateAsync(new TaskItem
        {
            Id = taskId,
            Title = "Updated",
            Description = "Updated desc",
            Status = "Done",
            DueDate = new DateTime(2026, 7, 11, 12, 0, 0, DateTimeKind.Utc),
            UserId = Guid.NewGuid()
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask_WhenTaskBelongsToUser()
    {
        await using var dbContext = CreateDbContext();
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();

        dbContext.Tasks.Add(new TaskItem
        {
            Id = taskId,
            Title = "Delete me",
            Description = "Delete",
            Status = "Planned",
            DueDate = new DateTime(2026, 7, 10, 12, 0, 0, DateTimeKind.Utc),
            UserId = userId
        });

        await dbContext.SaveChangesAsync();

        var repository = new TaskRepository(dbContext);

        var deleted = await repository.DeleteAsync(taskId, userId);

        Assert.True(deleted);
        Assert.False(await dbContext.Tasks.AnyAsync(task => task.Id == taskId));
    }

    private static TaskManagerDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<TaskManagerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TaskManagerDbContext(options);
    }
}
