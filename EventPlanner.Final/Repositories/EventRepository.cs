using Microsoft.EntityFrameworkCore;

public class EventRepository(EventPlannerDbContext db)
{
    public async Task<List<Event>> GetForUser(int userId, string? type = null)
    {
        var query = db.Events.Where(e => e.UserId == userId);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(e => e.Type == type.Trim());

        return await query.OrderBy(e => e.Date).ToListAsync();
    }

    public async Task<Event?> FindForUser(int userId, int eventId)
    {
        return await db.Events
            .FirstOrDefaultAsync(e => e.Id == eventId && e.UserId == userId);
    }

    public async Task Add(Event item)
    {
        db.Events.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task Save()
    {
        await db.SaveChangesAsync();
    }

    public async Task Delete(Event item)
    {
        db.Events.Remove(item);
        await db.SaveChangesAsync();
    }

    public Task<int> CountForUser(int userId) =>
        db.Events.CountAsync(e => e.UserId == userId);

    public Task<bool> Exists(int id) =>
        db.Events.AnyAsync(e => e.Id == id);
}
