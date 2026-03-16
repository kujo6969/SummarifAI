namespace MeetingAI.Core.Entities;

public class Meeting
{
    public Guid Id { get; set; }

    public string Title { get; set; } = "";

    public string Transcript { get; set; } = "";

    public string Summary { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}