using Bla.TaskManager.Application.Tasks;
using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.UnitTests.Tasks;

internal sealed class FakeTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> writableTasks;
    private readonly IReadOnlyList<TaskItem> tasks;

    public FakeTaskRepository(IReadOnlyList<TaskItem> tasks)
    {
        writableTasks = tasks.ToList();
        this.tasks = writableTasks;
    }

    public Task<IReadOnlyList<TaskItem>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<TaskItem>>(tasks.Where(task => task.UserId == userId).ToList());
    }

    public Task<TaskItem?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(tasks.SingleOrDefault(task => task.Id == id && task.UserId == userId));
    }

    public Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        writableTasks.Add(task);
        return Task.FromResult(task);
    }

    public Task<TaskItem?> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        var existingTask = writableTasks.SingleOrDefault(existing => existing.Id == task.Id);

        if (existingTask is null)
        {
            return Task.FromResult<TaskItem?>(null);
        }

        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.Status = task.Status;
        existingTask.DueDate = task.DueDate;
        existingTask.UserId = task.UserId;

        return Task.FromResult<TaskItem?>(existingTask);
    }

    public Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var existingTask = writableTasks.SingleOrDefault(task => task.Id == id && task.UserId == userId);

        if (existingTask is null)
        {
            return Task.FromResult(false);
        }

        writableTasks.Remove(existingTask);
        return Task.FromResult(true);
    }
}