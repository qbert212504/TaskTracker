using TaskTracker.Domain.Entities;

namespace TaskTracker.Services.Interfaces;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> LoadAsync();
    Task SaveAsync(IEnumerable<TaskItem> tasks);
}
