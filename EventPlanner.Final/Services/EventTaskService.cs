using EventPlanner.Final.Models;

public class EventTaskService(
    EventRepository events,
    EventTaskRepository tasks)
{
    //get tasks only if the user owns the event
    public async Task<List<EventTask>?> GetForEvent(int userId, int eventId)
    {
        if (await events.FindForUser(userId, eventId) == null)
            return null;

        return await tasks.GetForEvent(eventId);
    }

    //create a task for an event owned by the user
    public async Task<EventTask?> Create(int userId, int eventId, string? title)
    {
        if (await events.FindForUser(userId, eventId) == null)
            return null;

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title is required.");

        var task = new EventTask
        {
            EventId = eventId,
            Title = title.Trim()
        };

        await tasks.Add(task);
        return task;
    }

    public async Task<EventTask?> Find(int userId, int eventId, int taskId)
    {
        if (await events.FindForUser(userId, eventId) == null)
            return null;

        return await tasks.Find(eventId, taskId);
    }

    public async Task<EventTask?> SetCompleted(
        int userId, int eventId, int taskId, bool completed)
    {
        var task = await Find(userId, eventId, taskId);

        if (task == null)
            return null;

        task.IsCompleted = completed;
        await tasks.Save();

        return task;
    }

    public async Task<bool> Delete(int userId, int eventId, int taskId)
    {
        var task = await Find(userId, eventId, taskId);

        if (task == null)
            return false;

        await tasks.Delete(task);
        return true;
    }
}
