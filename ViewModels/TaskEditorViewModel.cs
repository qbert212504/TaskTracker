using TaskTracker.Domain.Enums;
using TaskTracker.Services.Interfaces;
using TaskTracker.ViewModels.Base;

namespace TaskTracker.ViewModels;

public sealed class TaskEditorViewModel : ViewModelBase
{
    private readonly ITaskService _service;
    private readonly TaskListViewModel _list;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }

    public RelayCommand SaveCommand { get; }

    public TaskEditorViewModel(ITaskService service, TaskListViewModel list)
    {
        _service = service;
        _list = list;
        SaveCommand = new RelayCommand(Save);
    }

    private async void Save()
    {
        var task = await _service.CreateAsync(
            Title, Description, Priority, DueDate);

        _list.Tasks.Add(task);
    }
}
