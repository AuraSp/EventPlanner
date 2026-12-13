namespace EventPlanner.Final.Models;

public class EventTask
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; }

    public Event Event { get; set; } = null!;
}
