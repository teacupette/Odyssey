using System.Text.Json.Serialization;

namespace Project.Core;

public class Station : MapObject
{
    [JsonInclude] private List<int> assignedUnitIDs= new List<int>(); 
    [JsonInclude] private StationType type;
    [JsonInclude] private int capacity;

    public Station(List<int> assignedUnitIDs, StationType type, int capacity, (int, int) position) : base(position)
    {
        this.assignedUnitIDs = assignedUnitIDs;
        this.type = type;
        this.capacity = capacity;
    }
    public List<int> getUnitIDs()
    {
        return assignedUnitIDs;
    }
}