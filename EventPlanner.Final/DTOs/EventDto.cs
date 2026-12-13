public record EventDto(
    int Id,
    string Type,
    string Name,
    string Date,
    string Time,
    string Location,
    int GuestCount,
    string Notes)
{
    public static EventDto From(Event e) =>
        new(e.Id, e.Type, e.Name, e.Date,
            e.Time, e.Location, e.GuestCount, e.Notes);
}
