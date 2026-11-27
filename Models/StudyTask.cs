namespace SilversTasks.Models;

public enum StudyTaskStatus { ToDo = 1, InProgress = 2, Done = 3 }

public class StudyTask
{
    public int Id { get; internal set; }
    public int AreaId { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime? DueDate { get; init; }
    public StudyTaskStatus Status { get; internal set; } = StudyTaskStatus.ToDo;
}
