using Project.Core;

public class DataStation : DataObject
{
    private StationType stationType;
    private int capacity;
    private List<int> assignedUnitIDs;
    public DataStation(int ID, string name, int[] position, StationType stationType, List<int> assignedUnitIDs, int capacity) : base(ID,name,position)
    {
        this.stationType = stationType;
        this.assignedUnitIDs = assignedUnitIDs;
        this.capacity = capacity;
    }
}