namespace SilversTasks.Models;

public class StudySession
{
    public int Id { get; internal set; }
    public int AreaId { get; init; }
    public string Subject { get; init; } = string.Empty;
    public string Topic { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public int DurationInMinutes { get; init; }
}
