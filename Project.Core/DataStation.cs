using System.Text.Json.Serialization;
using Project.Core;

public class DataStation : DataObject
{
    [JsonInclude] public StationType stationType { get; private set; }
    public DataStation(string name, StationType stationType, int[] position) : base(name, position)
    {
        this.stationType = stationType;
    }
}