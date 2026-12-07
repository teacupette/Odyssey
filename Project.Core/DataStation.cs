using Project.Core;

public class DataStation : DataObject
{
    public StationType stationType { get; private set; }
    public int capacity { get; private set; }
    public List<int> assignedUnitIDs { get; private set; }
    public DataStation(int ID, string name, int[] position, StationType stationType, List<int> assignedUnitIDs, int capacity) : base(ID,name,position)
    {
        this.stationType = stationType;
        this.assignedUnitIDs = assignedUnitIDs;
        this.capacity = capacity;
    }
}