using System.Globalization;

public class EventService(
    EventRepository events,
    EventTaskRepository tasks)
{
    public Task<List<Event>> GetForUser(int userId, string? type = null)
    {
        return events.GetForUser(userId, type);
    }

    public Task<Event?> FindForUser(int userId, int eventId)
    {
        return events.FindForUser(userId, eventId);
    }

    public async Task<Event> Create(int userId, EventRequest request)
    {
        Validate(request);

        var item = new Event(
            0, request.Type, request.Name, request.Date,
            request.Time, request.Location, request.GuestCount,
            request.Notes ?? "", userId);

        await events.Add(item);
        return item;
    }

    private static void Validate(EventRequest request)
    {
        if (request.Type is not ("Wedding" or "Other event") ||
            string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Location) ||
            request.GuestCount <= 0 ||
            !DateTime.TryParseExact(request.Date, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ||
            date.Date < DateTime.Today ||
            date.Date > DateTime.Today.AddYears(3) ||
            !TimeOnly.TryParseExact(request.Time, "HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            throw new ArgumentException("Invalid event information.");
        }

    }

    public async Task<Event?> Update(int userId, int id, EventRequest request)
    {
        var item = await events.FindForUser(userId, id);

        if (item == null)
            return null;

        Validate(request);

        item.UpdateDetails(
            request.Type, request.Name, request.Date,
            request.Time, request.Location,
            request.GuestCount, request.Notes ?? "");

        await events.Save();
        return item;
    }

    public async Task<bool> Delete(int userId, int id)
    {
        var item = await events.FindForUser(userId, id);

        if (item == null)
            return false;

        await events.Delete(item);
        return true;
    }

    public async Task<(int Events, int Tasks, int CompletedTasks)> GetStatistics(int userId)
    {
        int eventCount = await events.CountForUser(userId);
        var (total, completed) = await tasks.CountForUser(userId);

        return (eventCount, total, completed);
    }

    public Task<bool> Exists(int id) =>
        events.Exists(id);
}
