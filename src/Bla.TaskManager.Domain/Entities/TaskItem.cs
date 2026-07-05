namespace Bla.TaskManager.Domain.Entities;

public sealed class TaskItem
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }

    public Guid UserId { get; set; }
}