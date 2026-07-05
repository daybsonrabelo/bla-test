using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Tasks.GetTasks;

public sealed class GetTasksQueryService
{
    private readonly ITaskRepository taskRepository;

    public GetTasksQueryService(ITaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<TaskDto>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tasks = await taskRepository.GetAllAsync(userId, cancellationToken);

        return tasks.Select(Map).ToList();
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