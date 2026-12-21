using System.Text.Json.Serialization;

public abstract class DataObject
{

    [JsonInclude] public string name { get; protected set; }
    [JsonInclude] public int[] position { get; protected set; }
    public DataObject(string name, int[] position)
    {
        this.name = name;
        this.position = position;
    }

}