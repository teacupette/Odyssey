using System.Text.Json.Serialization;
using Project.Core;

public class DataIncident : DataObject
{
    // FRONT LAYER DOESN'T NEED THIS INFO
    //private IncidentType incidentType;
    //private IncidentStatus incidentStatus;
    //private IncidentPriority incidentPriority;
    [JsonInclude] public string call { get; private set; }
    [JsonInclude] public string description { get; private set; }
    [JsonInclude] private IncidentType type { get; set; } //checked by user
    [JsonInclude] private IncidentStatus status { get; set; } //changed automaticly
    [JsonInclude] private IncidentPriority priority { get; set; } //checked by user
    
    public DataIncident(int ID, string name, string call, string description, int[] position) : base(ID,name,position)
    {
        this.call = call;
        this.description = description;
    }
}