namespace Bla.TaskManager.Application.Tasks.DeleteTask;

public sealed class DeleteTaskCommandService
{
    private readonly ITaskRepository taskRepository;

    public DeleteTaskCommandService(ITaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }

    public Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return taskRepository.DeleteAsync(id, userId, cancellationToken);
    }
}