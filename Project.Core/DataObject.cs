using System.Text.Json.Serialization;

public class DataObject
{
    [JsonInclude] public int ID { get; protected set; }
    [JsonInclude] public string name { get; protected set; }
    [JsonInclude] public int[] position { get; protected set; }
    public DataObject(int ID, string name, int[] position)
    {
        this.ID = ID;
        this.name = name;
        this.position = position;
    }
    public void setId(int NewID)
    {
        ID = NewID;
    }

}