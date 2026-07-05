using Bla.TaskManager.Domain.Entities;

namespace Bla.TaskManager.Application.Tasks.CreateTask;

public sealed class CreateTaskCommandService
{
    private readonly ITaskRepository taskRepository;

    public CreateTaskCommandService(ITaskRepository taskRepository)
    {
        this.taskRepository = taskRepository;
    }

    public async Task<TaskDto> CreateAsync(CreateTaskCommand command, CancellationToken cancellationToken = default)
    {
        Validate(command);

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = command.Title.Trim(),
            Description = command.Description.Trim(),
            Status = command.Status.Trim(),
            DueDate = command.DueDate,
            UserId = command.UserId
        };

        var createdTask = await taskRepository.AddAsync(task, cancellationToken);

        return new TaskDto(
            createdTask.Id,
            createdTask.Title,
            createdTask.Description,
            createdTask.Status,
            createdTask.DueDate,
            createdTask.UserId);
    }

    private static void Validate(CreateTaskCommand command)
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