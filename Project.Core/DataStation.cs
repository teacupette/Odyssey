using System.Text.Json.Serialization;
using Project.Core;

public class DataStation : DataObject
{
    [JsonInclude] public StationType stationType { get; private set; }
    [JsonInclude] public int capacity { get; private set; }
    [JsonInclude] public List<int> assignedUnitIDs { get; private set; }
    public DataStation(int ID, string name, List<int> assignedUnitIDs, StationType stationType, int capacity,  int[] position) : base(ID,name,position)
    {
        this.stationType = stationType;
        this.assignedUnitIDs = assignedUnitIDs;
        this.capacity = capacity;
    }
}