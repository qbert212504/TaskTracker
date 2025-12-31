using DomainTaskStatus = TaskTracker.Domain.Enums.TaskStatus;
using TaskTracker.Domain.Enums;
using TaskTracker.Domain.Rules;

namespace TaskTracker.Domain.Entities;

public sealed class TaskItem
{
    public Guid Id { get; init; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DomainTaskStatus Status { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; init; }

    public TaskItem(
        Guid id,
        string title,
        string? description,
        TaskPriority priority,
        DomainTaskStatus status,
        DateTime? dueDate,
        DateTime createdAt)
    {
        TaskRules.EnsureValidTitle(title);

        Id = id;
        Title = title.Trim();
        Description = description;
        Priority = priority;
        Status = status;
        DueDate = dueDate;
        CreatedAt = createdAt;
    }

    public void ChangeStatus(DomainTaskStatus status)
    {
        Status = status;
    }
}
