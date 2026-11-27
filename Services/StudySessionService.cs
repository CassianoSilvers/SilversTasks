using SilversTasks.Models;

namespace SilversTasks.Services;

public class StudySessionService
{
    private readonly List<StudyArea> _areas = new();
    private readonly List<StudyTask> _tasks = new();
    private readonly List<StudySession> _sessions = new();
    private int _nextAreaId = 1;
    private int _nextTaskId = 1;
    private int _nextSessionId = 1;

    public StudyArea AddArea(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome da área é obrigatório.");
        var area = new StudyArea { Id = _nextAreaId++, Name = name.Trim() };
        _areas.Add(area);
        return area;
    }

    public IReadOnlyList<StudyArea> GetAreas() => _areas.AsReadOnly();

    public StudyTask AddTask(int areaId, string title, DateTime? dueDate = null)
    {
        EnsureAreaExists(areaId);
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("O título da tarefa é obrigatório.");
        var task = new StudyTask { Id = _nextTaskId++, AreaId = areaId, Title = title.Trim(), DueDate = dueDate?.Date };
        _tasks.Add(task);
        return task;
    }

    public IReadOnlyList<StudyTask> GetTasks(int areaId)
    {
        EnsureAreaExists(areaId);
        return _tasks.Where(task => task.AreaId == areaId).ToList().AsReadOnly();
    }

    public void UpdateTaskStatus(int taskId, StudyTaskStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Status inválido.");
        var task = _tasks.Find(task => task.Id == taskId)
            ?? throw new ArgumentException("Tarefa não encontrada.");
        task.Status = status;
    }

    public void AddSession(StudySession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        EnsureAreaExists(session.AreaId);
        if (string.IsNullOrWhiteSpace(session.Subject) || string.IsNullOrWhiteSpace(session.Topic))
            throw new ArgumentException("Matéria e tópico são obrigatórios.");
        if (session.DurationInMinutes <= 0)
            throw new ArgumentException("A duração deve ser maior que zero.");
        if (session.Date == default)
            throw new ArgumentException("A data da sessão é obrigatória.");
        if (_sessions.Contains(session))
            throw new ArgumentException("Esta sessão já foi cadastrada.");
        session.Id = _nextSessionId++;
        _sessions.Add(session);
    }

    public IReadOnlyList<StudySession> GetSessions(int areaId)
    {
        EnsureAreaExists(areaId);
        return _sessions.Where(session => session.AreaId == areaId).ToList().AsReadOnly();
    }

    public long GetTotalStudyTimeInMinutes(int areaId) =>
        GetSessions(areaId).Sum(session => (long)session.DurationInMinutes);

    private void EnsureAreaExists(int areaId)
    {
        if (!_areas.Exists(area => area.Id == areaId))
            throw new ArgumentException("Área não encontrada.");
    }
}
