namespace TaskTracker.Domain.Rules;

public static class TaskRules
{
    public static void EnsureValidTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title is required.");

        if (title.Length > 200)
            throw new ArgumentException("Task title cannot exceed 200 characters.");
    }
}
