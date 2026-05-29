namespace SilversTasks.Models;

public class StudySession
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int DurationInMinutes { get; set; }

}