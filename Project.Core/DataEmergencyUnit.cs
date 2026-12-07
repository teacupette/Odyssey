using Project.Core;

public class DataEmergencyUnit : DataObject
{
    public EmergencyUnitType emergencyUnitType { get; private set; }
    public int homeStationID { get; private set; }
    public DataEmergencyUnit(int ID, string name, int[] position, EmergencyUnitType emergencyUnitType, int homeStationID) : base(ID,name,position)
    {
        this.emergencyUnitType = emergencyUnitType;
        this.homeStationID = homeStationID;
    }
}