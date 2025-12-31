using DomainTaskStatus = TaskTracker.Domain.Enums.TaskStatus;

using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;

namespace TaskTracker.Services.Interfaces;

public interface ITaskService
{
    Task<IReadOnlyList<TaskItem>> GetAllAsync();

    Task<TaskItem> CreateAsync(
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDate);

    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(Guid taskId);
    Task ChangeStatusAsync(Guid taskId, TaskStatus status);
}
