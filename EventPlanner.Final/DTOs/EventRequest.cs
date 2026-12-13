public record EventRequest(
    string Type,
    string Name,
    string Date,
    string Time,
    string Location,
    int GuestCount,
    string Notes);
