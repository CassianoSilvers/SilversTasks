using SilversTasks.Models;

namespace SilversTasks.Services;

public class StudySessionService
{
    private List<StudySession> _studySessions = new();

    public void AddSession(StudySession session)
    {
        _studySessions.Add(session);
    }

    public List<StudySession> GetAllSessions()
    {
        return _studySessions;
    }
    
}



