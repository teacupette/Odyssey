using System.Text.Json.Serialization;
using Project.Core;

public class DataIncident : DataObject
{
    // FRONT LAYER DOESN'T NEED THIS INFO
    //private IncidentType incidentType;
    //private IncidentStatus incidentStatus;
    //private IncidentPriority incidentPriority;
    [JsonInclude] public string call { get; private set; }
    [JsonInclude] public string description { get; set; }

    public IncidentStatus status { get; set; } = IncidentStatus.Incoming;
    public IncidentPriority? priorityGuess { get; set; } = IncidentPriority.Unassigned;
    public IncidentType? typeGuess { get; set; } = IncidentType.Unassigned;


    public DataIncident(string name, string call, string description, int[] position) : base(name, position)
    {
        this.call = call;
        this.description = description;
    }
}