using System.Text.Json.Serialization;
using Project.Core;

public class DataEmergencyUnit : DataObject
{
    [JsonInclude] public EmergencyUnitType emergencyUnitType { get; private set; }
    [JsonInclude] public int homeStationID { get; private set; }
    [JsonInclude] public AvailabilityStatus status { get; private set; }
    public DataEmergencyUnit(int ID, string name, EmergencyUnitType emergencyUnitType, int homeStationID, AvailabilityStatus status, int[] position) : base(ID,name,position)
    {
        this.emergencyUnitType = emergencyUnitType;
        this.homeStationID = homeStationID;
        this.status = status;
    }

    public void SetStatus(AvailabilityStatus status)
    {
        this.status = status;
    }
}