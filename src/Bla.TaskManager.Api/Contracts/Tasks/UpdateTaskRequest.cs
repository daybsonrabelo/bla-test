namespace Bla.TaskManager.Api.Contracts.Tasks;

public sealed record UpdateTaskRequest(
    string Title,
    string Description,
    string Status,
    DateTime DueDate);