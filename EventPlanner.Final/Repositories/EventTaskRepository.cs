using Microsoft.EntityFrameworkCore;
using EventPlanner.Final.Models;

public class EventTaskRepository(EventPlannerDbContext db)
{
    public Task<List<EventTask>> GetForEvent(int eventId) =>
        db.EventTasks
            .Where(t => t.EventId == eventId)
            .ToListAsync();

    public Task<EventTask?> Find(int eventId, int taskId) =>
        db.EventTasks
            .FirstOrDefaultAsync(t => t.EventId == eventId && t.Id == taskId);

    public async Task Add(EventTask task)
    {
        db.EventTasks.Add(task);
        await db.SaveChangesAsync();
    }

    public Task Save() => db.SaveChangesAsync();

    public async Task Delete(EventTask task)
    {
        db.EventTasks.Remove(task);
        await db.SaveChangesAsync();
    }

    public async Task<(int Total, int Completed)> CountForUser(int userId)
    {
        var query = db.EventTasks.Where(t => t.Event.UserId == userId);

        return (
            await query.CountAsync(),
            await query.CountAsync(t => t.IsCompleted)
        );
    }
}
