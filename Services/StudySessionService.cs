using SilversTasks.Models;

namespace SilversTasks.Services;

public class StudySessionService
{
    private List<StudySession> _studySessions = new();
    private int _nextId = 1;

    public void AddSession(StudySession session)
    {
        session.Id = _nextId;
        _nextId++;

        _studySessions.Add(session);
    }

    public List<StudySession> GetAllSessions()
    {
        return _studySessions;
    }

    public int GetTotalStudyTimeInMinutes()
    {
        int total = 0;

        foreach (StudySession session in _studySessions)
        {
            total += session.DurationInMinutes;
        }

        return total;
    }
}
