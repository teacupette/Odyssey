using System.Net;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Project.Core;

public class Incident : MapObject
{
    [JsonInclude] private DataIncident dataIncident;
    [JsonInclude] private IncidentType type { get; set; } //checked by user
    [JsonInclude] private IncidentStatus status { get; set; } //changed automaticly
    [JsonInclude] private IncidentPriority priority { get; set; } //checked by user




    public Incident(IncidentType type, IncidentStatus status, IncidentPriority priority, DataIncident dataIncident) : base(dataIncident.position)
    {
        this.type = type;
        this.status = status;
        this.priority = priority;
        this.dataIncident = dataIncident;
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
        return dataIncident.description; //this is just temporary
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
        return dataIncident.ID;
    }

    public DataIncident GetDataIncident()
    {
        return dataIncident;
    }
}