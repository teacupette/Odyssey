using Project.Core;

public class DataEmergencyUnit : DataObject
{
    private EmergencyUnitType emergencyUnitType;
    private int homeStationID;
    public DataEmergencyUnit(int ID, string name, int[] position, EmergencyUnitType emergencyUnitType, int homeStationID) : base(ID,name,position)
    {
        this.emergencyUnitType = emergencyUnitType;
        this.homeStationID = homeStationID;
    }
}