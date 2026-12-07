using System.Net;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Project.Core;

public class Incident : MapObject
{
    [JsonInclude] private int IncidentID { get; set; }
    [JsonInclude] private string name;
    [JsonInclude] private IncidentType type { get; set; } //checked by user
    [JsonInclude] private IncidentStatus status { get; set; } //changed automaticly
    [JsonInclude] private IncidentPriority priority { get; set; } //checked by user
    [JsonInclude] private List<int> unitAssignement = new List<int>();
    [JsonInclude] private string call;
    [JsonInclude] private string description { get; set; } = String.Empty; //input by user

    public Incident(int IncidentID, string name, IncidentType type, IncidentStatus status, IncidentPriority priority, string call, string description, int[] position) : base(position)
    {
        this.IncidentID = IncidentID;
        this.name = name;
        this.type = type;
        this.status = status;
        this.priority = priority;
        this.call = call;
        this.description = description;
        this.position = position;
    }

    public void updateStatus(IncidentStatus status)
    {
        this.status = status;
    }

    public void updatePriority(IncidentPriority priority)
    {
        this.priority = priority;
    }

    public string getInformation()
    {
        return description; //this is just temporary
    }

    public IncidentType getIncidentType()
    {
        return type;
    }

    public IncidentPriority getIncidentPriority()
    {
        return priority;
    }

    public IncidentStatus getIncidentStatus()
    {
        return status;
    }

    public int getIncidentId()
    {
        return IncidentID;
    }
}