namespace Bla.TaskManager.Api.Contracts.Tasks;

public sealed record CreateTaskRequest(
    string Title,
    string Description,
    string Status,
    DateTime DueDate);