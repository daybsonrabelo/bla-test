using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Tasks.UpdateTask;

public sealed class UpdateTaskCommandService
{
    private readonly ITaskRepository taskRepository;

    public UpdateTaskCommandService(ITaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }

    public async Task<TaskDto?> UpdateAsync(Guid id, UpdateTaskCommand command, CancellationToken cancellationToken = default)
    {
        Validate(command);

        var task = new TaskItem
        {
            Id = id,
            Title = command.Title.Trim(),
            Description = command.Description.Trim(),
            Status = command.Status.Trim(),
            DueDate = command.DueDate,
            UserId = command.UserId
        };

        var updatedTask = await taskRepository.UpdateAsync(task, cancellationToken);

        return updatedTask is null
            ? null
            : new TaskDto(
                updatedTask.Id,
                updatedTask.Title,
                updatedTask.Description,
                updatedTask.Status,
                updatedTask.DueDate,
                updatedTask.UserId);
    }

    private static void Validate(UpdateTaskCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
        {
            throw new ArgumentException("Title is required.", nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.Description))
        {
            throw new ArgumentException("Description is required.", nameof(command));
        }

        if (string.IsNullOrWhiteSpace(command.Status))
        {
            throw new ArgumentException("Status is required.", nameof(command));
        }

        if (command.UserId == Guid.Empty)
        {
            throw new ArgumentException("UserId is required.", nameof(command));
        }
    }
}