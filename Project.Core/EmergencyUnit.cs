using System.Text.Json.Serialization;
namespace Project.Core;

public class EmergencyUnit : MapObject
{
    [JsonInclude] private int EmergencyUnitID;
    [JsonInclude] private string name;
    [JsonInclude] private EmergencyUnitType type;

    [JsonInclude] private int homeStation;

    [JsonInclude] private AvailabilityStatus status;

    private Incident? AssignedIncident;

    //methods to be implemented
    public EmergencyUnit(int EmergencyUnitID, string name, EmergencyUnitType type, int homeStation, AvailabilityStatus status, int[] position) : base(position)
    {
        this.EmergencyUnitID = EmergencyUnitID;
        this.name = name;
        this.type = type;
        this.homeStation = homeStation;
        this.status = status;
        this.position = position;
    }

    public Incident getAssignedIncident()
    {
        if (AssignedIncident == null)
        {
            throw new Exception("No incident assigned to this unit.");
        }
        
        return AssignedIncident;
    }

    public AvailabilityStatus GetStatus()
    {
        return status;
    }
    public int getUnitId()
    {
        return EmergencyUnitID;
    }
    public void setUnitId(int NewID)
    {
        EmergencyUnitID = NewID;
    }
    public void SetStatus(AvailabilityStatus status)
    {
        this.status = status;
    }

    public void setAssignedIncident(Incident incident)
    {
        this.AssignedIncident = incident;
    }
}
