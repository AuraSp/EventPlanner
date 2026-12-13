using EventPlanner.Final.Models;

public record CreateTaskRequest(string? Title);

public record TaskDto(int Id, string Title, bool IsCompleted)
{
    public static TaskDto From(EventTask task) =>
        new(task.Id, task.Title, task.IsCompleted);
}
public record UpdateTaskRequest(bool? IsCompleted);
