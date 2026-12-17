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
    public IncidentType? typeGuess { get; set; } //checked by user
    [JsonPropertyName("status")]
    public IncidentStatus? statusGuess { get; set; } //changed automaticly
    [JsonPropertyName("priority")]
    public IncidentPriority? priorityGuess { get; set; } //checked by user
    
    public DataIncident(int ID, string name, string call, string description, int[] position) : base(ID,name,position)
    {
        this.call = call;
        this.description = description;
    }
}