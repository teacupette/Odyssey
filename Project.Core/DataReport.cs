using Project.Core;

public class DataReport
{
    public int Score;
    public IncidentType[] CorrectType;
    public IncidentType[] GuessedType;
    public EmergencyUnitType[] CorrectUnitsSent;
    public HashSet<EmergencyUnitType>[] GuessedUnitsSent;
    public IncidentPriority[] CorrectPriorities;
    public IncidentPriority[] GuessedPriorities;
    public DateTime TimeStart;
    public DateTime TimeEnd;
    public DataReport
    (
        int score,
        IncidentType[] correcttype,
        IncidentType[] guessedtype,
        EmergencyUnitType[] correctunitssent,
        HashSet<EmergencyUnitType>[] guessedunitssent,
        IncidentPriority[] correctpriorities,
        IncidentPriority[] guessedpriorities,
        DateTime starttime,
        DateTime endtime
    )
    {
        Score = score;
        CorrectType = correcttype;
        GuessedType = guessedtype;
        CorrectUnitsSent = correctunitssent;
        GuessedUnitsSent = guessedunitssent;
        CorrectPriorities = correctpriorities;
        GuessedPriorities = guessedpriorities;
        TimeStart = starttime;
        TimeEnd = endtime;
    }
}