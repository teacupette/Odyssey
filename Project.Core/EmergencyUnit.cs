using System.Text.Json.Serialization;
namespace Project.Core;

public class EmergencyUnit : MapObject
{
    [JsonInclude] private DataEmergencyUnit dataEmergencyUnit;

    private Incident? AssignedIncident;

    //methods to be implemented
    public EmergencyUnit(DataEmergencyUnit dataEmergencyUnit) : base(dataEmergencyUnit.position)
    {
        this.dataEmergencyUnit = dataEmergencyUnit;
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
        return dataEmergencyUnit.status;
    }
    public int getUnitId()
    {
        return dataEmergencyUnit.ID;
    }
    public void setUnitId(int NewID)
    {
        dataEmergencyUnit.setId(NewID);
    }
    public void SetStatus(AvailabilityStatus newStatus)
    {
        dataEmergencyUnit.SetStatus(newStatus);
    }

    public void setAssignedIncident(Incident incident)
    {
        this.AssignedIncident = incident;
    }

    public DataEmergencyUnit GetDataEmergencyUnit()
    {
        return dataEmergencyUnit;
    }
}
