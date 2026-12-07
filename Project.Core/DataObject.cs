public class DataObject
{
    public int ID { get; protected set; }
    public string name { get; protected set; }
    public int[] position { get; protected set; }
    public DataObject(int ID, string name, int[] position)
    {
        this.ID = ID;
        this.name = name;
        this.position = position;
    }
}