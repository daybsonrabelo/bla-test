using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Tasks;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);

    Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task<TaskItem?> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
}