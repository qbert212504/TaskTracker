using TaskTracker.Domain.Entities;
using TaskTracker.Domain.Enums;
using Xunit;

public class TaskItemTests
{
    [Fact]
    public void Creating_Task_With_Empty_Title_Should_Throw()
    {
        Assert.Throws<ArgumentException>(() =>
            new TaskItem(
                Guid.NewGuid(),
                "",
                null,
                TaskPriority.Medium,
                TaskStatus.Todo,
                null,
                DateTime.Now));
    }

    [Fact]
    public void Task_Should_Be_Overdue_When_DueDate_Passed_And_Not_Done()
    {
        var task = new TaskItem(
            Guid.NewGuid(),
            "Test",
            null,
            TaskPriority.High,
            TaskStatus.Todo,
            DateTime.Today.AddDays(-1),
            DateTime.Today);

        Assert.True(task.IsOverdue(DateTime.Today));
    }

    [Fact]
    public void Done_Task_Should_Not_Be_Overdue()
    {
        var task = new TaskItem(
            Guid.NewGuid(),
            "Test",
            null,
            TaskPriority.High,
            TaskStatus.Done,
            DateTime.Today.AddDays(-1),
            DateTime.Today);

        Assert.False(task.IsOverdue(DateTime.Today));
    }
}
