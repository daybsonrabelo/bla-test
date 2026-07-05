using Bla.TaskManager.Application.Tasks;
using Bla.TaskManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bla.TaskManager.Infrastructure.Persistence.Repositories;

public sealed class TaskRepository : ITaskRepository
{
    private readonly TaskManagerDbContext dbContext;

    public TaskRepository(TaskManagerDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

        public async Task<IReadOnlyList<TaskItem>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tasks
            .AsNoTracking()
            .Where(task => task.UserId == userId)
            .OrderBy(task => task.DueDate)
            .ToListAsync(cancellationToken);
    }

        public async Task<TaskItem?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tasks
            .AsNoTracking()
            .SingleOrDefaultAsync(task => task.Id == id && task.UserId == userId, cancellationToken);
    }

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        var existingTask = await dbContext.Tasks.SingleOrDefaultAsync(existing => existing.Id == task.Id && existing.UserId == task.UserId, cancellationToken);

        if (existingTask is null)
        {
            return null;
        }

        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.Status = task.Status;
        existingTask.DueDate = task.DueDate;
        existingTask.UserId = task.UserId;

        await dbContext.SaveChangesAsync(cancellationToken);

        return existingTask;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var existingTask = await dbContext.Tasks.SingleOrDefaultAsync(task => task.Id == id && task.UserId == userId, cancellationToken);

        if (existingTask is null)
        {
            return false;
        }

        dbContext.Tasks.Remove(existingTask);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}