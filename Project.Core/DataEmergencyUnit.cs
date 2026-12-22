using System.Text.Json.Serialization;
using Project.Core;

public class DataEmergencyUnit : DataObject
{
    [JsonInclude] public EmergencyUnitType emergencyUnitType { get; private set; }
    public AvailabilityStatus status { get; private set; }
    public DataEmergencyUnit(string name, EmergencyUnitType emergencyUnitType, int[] position) : base(name, position)
    {
        this.emergencyUnitType = emergencyUnitType;
        this.status = AvailabilityStatus.Available;
    }

    internal void SetStatus(AvailabilityStatus status)
    {
        this.status = status;
    }
}