using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Tasks.GetTaskById;

public sealed class GetTaskByIdQueryService
{
    private readonly ITaskRepository taskRepository;

    public GetTaskByIdQueryService(ITaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }

    public async Task<TaskDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var task = await taskRepository.GetByIdAsync(id, userId, cancellationToken);

        return task is null ? null : Map(task);
    }

    private static TaskDto Map(TaskItem task)
    {
        return new TaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.DueDate,
            task.UserId);
    }
}