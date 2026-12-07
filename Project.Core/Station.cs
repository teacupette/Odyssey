using System.Text.Json.Serialization;

namespace Project.Core;

public class Station : MapObject
{
    [JsonInclude] private int StationID;
    [JsonInclude] private string name;
    [JsonInclude] private List<int> assignedUnitIDs= new List<int>(); 
    [JsonInclude] private StationType type;
    [JsonInclude] private int capacity;

    public Station(int StationID, string name, List<int> assignedUnitIDs, StationType type, int capacity, int[] position) : base(position)
    {
        this.StationID = StationID;
        this.name = name;
        this.assignedUnitIDs = assignedUnitIDs;
        this.type = type;
        this.capacity = capacity;
        this.position = position;
    }
    public string getUnitIDs()
    {
        return string.Join(", ", assignedUnitIDs);
        // i hope this works for reading the values from this, it returns the list and i had no idea how else to do this
    }
    public int getStationID()
    {
        return StationID;
    }
}