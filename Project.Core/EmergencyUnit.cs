using System.Text.Json.Serialization;
namespace Project.Core;

internal class EmergencyUnit 
{
    [JsonInclude] private DataEmergencyUnit dataEmergencyUnit;


    //methods to be implemented
    public EmergencyUnit(DataEmergencyUnit dataEmergencyUnit) 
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
