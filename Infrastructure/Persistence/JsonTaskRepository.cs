using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Persistence.Models;
using TaskTracker.Infrastructure.Serialization;
using TaskTracker.Services.Interfaces;

namespace TaskTracker.Infrastructure.Persistence;

public sealed class JsonTaskRepository : ITaskRepository
{
    private readonly JsonFileService _fileService;
    private readonly string _filePath;

    public JsonTaskRepository(JsonFileService fileService)
    {
        _fileService = fileService;
        _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TaskTracker",
            "tasks.json");
    }

    public async Task<IReadOnlyList<TaskItem>> LoadAsync()
    {
        var dtos = await _fileService.ReadAsync<List<TaskDto>>(_filePath)
                   ?? new List<TaskDto>();

        return dtos.Select(d => new TaskItem(
            d.Id,
            d.Title,
            d.Description,
            d.Priority,
            d.Status,
            d.DueDate,
            d.CreatedAt)).ToList();
    }

    public async Task SaveAsync(IEnumerable<TaskItem> tasks)
    {
        var dtos = tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Priority = t.Priority,
            Status = t.Status,
            DueDate = t.DueDate,
            CreatedAt = t.CreatedAt
        }).ToList();

        await _fileService.WriteAsync(_filePath, dtos);
    }
}
