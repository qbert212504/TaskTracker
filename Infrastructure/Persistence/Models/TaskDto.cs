using DomainTaskStatus = TaskTracker.Domain.Enums.TaskStatus;

using TaskTracker.Domain.Enums;

namespace TaskTracker.Infrastructure.Persistence.Models;

internal sealed class TaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
