using TaskTracker.Services.Interfaces;
using TaskTracker.ViewModels.Base;

namespace TaskTracker.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    public TaskListViewModel TaskList { get; }
    public TaskEditorViewModel TaskEditor { get; }

    public MainViewModel(ITaskService service)
    {
        TaskList = new TaskListViewModel(service);
        TaskEditor = new TaskEditorViewModel(service, TaskList);
    }
}
