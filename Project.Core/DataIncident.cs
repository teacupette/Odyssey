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
    [JsonPropertyName("type")]
    public IncidentType? _typeGuess { get; set; } = IncidentType.Unassigned; //checked by user
    [JsonPropertyName("status")]
    public IncidentStatus? statusGuess { get; set; } //changed automaticly
    [JsonPropertyName("priority")]
    public IncidentPriority? _priorityGuess { get; set; } = IncidentPriority.Unassigned; //checked by user


    public IncidentPriority? priorityGuess { get; set; }
    public IncidentType? typeGuess { get; set; }


    public DataIncident(int ID, string name, string call, string description, int[] position) : base(ID, name, position)
    {
        this.call = call;
        this.description = description;


        //tmp solution (by Marc)
        this.priorityGuess = null;
        this.typeGuess = null;
    }
}