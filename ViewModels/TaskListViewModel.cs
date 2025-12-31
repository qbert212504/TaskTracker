using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;
using TaskTracker.Services.Interfaces;
using TaskTracker.ViewModels.Base;

namespace TaskTracker.ViewModels;

public sealed class TaskListViewModel : ViewModelBase
{
    private readonly ITaskService _service;

    public ObservableCollection<TaskItem> Tasks { get; } = new();
    public ICollectionView PendingTasksView { get; }
    public ICollectionView DoneTasksView { get; }

    public TaskListViewModel(ITaskService service)
    {
        _service = service;

        PendingTasksView = CollectionViewSource.GetDefaultView(Tasks);
        PendingTasksView.Filter = t => ((TaskItem)t).Status != TaskStatus.Done;

        DoneTasksView = new ListCollectionView(Tasks);
        DoneTasksView.Filter = t => ((TaskItem)t).Status == TaskStatus.Done;

        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        foreach (var task in await _service.GetAllAsync())
            Tasks.Add(task);
    }
}
