using System.Text.Json.Serialization;
using Project.Core;

public class DataStation : DataObject
{
    [JsonInclude] public StationType stationType { get; private set; }
    [JsonInclude] public List<int> assignedUnitIDs { get; private set; }
    public DataStation(string name, List<int> assignedUnitIDs, StationType stationType, int[] position) : base(name, position)
    {
        this.stationType = stationType;
        this.assignedUnitIDs = assignedUnitIDs;
    }
}