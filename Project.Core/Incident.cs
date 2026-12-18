using System.Text.Json.Serialization;

namespace Project.Core;

public class Incident : MapObject
{
    [JsonInclude] private DataIncident dataIncident;
    [JsonInclude] private IncidentType type { get; set; }
    [JsonInclude] private IncidentPriority priority { get; set; }




    public Incident(IncidentType type, IncidentPriority priority, DataIncident dataIncident) : base(dataIncident.position)
    {
        this.type = type;
        this.priority = priority;
        this.dataIncident = dataIncident;
    }

    public void setStatus(IncidentStatus status)
    {
        dataIncident.status = status;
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
        return dataIncident.status;
    }

    public DataIncident GetDataIncident()
    {
        return dataIncident;
    }
}