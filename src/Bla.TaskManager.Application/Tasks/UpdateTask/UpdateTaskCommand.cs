namespace Bla.TaskManager.Application.Tasks.UpdateTask;

public sealed record UpdateTaskCommand(
    string Title,
    string Description,
    string Status,
    DateTime DueDate,
    Guid UserId);