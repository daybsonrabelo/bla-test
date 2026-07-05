namespace Bla.TaskManager.Application.Tasks.CreateTask;

public sealed record CreateTaskCommand(
    string Title,
    string Description,
    string Status,
    DateTime DueDate,
    Guid UserId);