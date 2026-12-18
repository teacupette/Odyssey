using System.Text.Json.Serialization;
namespace Project.Core;

public class EmergencyUnit : MapObject
{
    [JsonInclude] private DataEmergencyUnit dataEmergencyUnit;


    //methods to be implemented
    public EmergencyUnit(DataEmergencyUnit dataEmergencyUnit) : base(dataEmergencyUnit.position)
    {
        this.dataEmergencyUnit = dataEmergencyUnit;
    }


    public AvailabilityStatus GetStatus()
    {
        return dataEmergencyUnit.status;
    }
    public void SetStatus(AvailabilityStatus newStatus)
    {
        dataEmergencyUnit.SetStatus(newStatus);
    }
    public DataEmergencyUnit GetDataEmergencyUnit()
    {
        return dataEmergencyUnit;
    }
}
