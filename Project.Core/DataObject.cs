public class DataObject
{
    protected int ID;
    protected string name;
    protected int[] position;
    public DataObject(int ID, string name, int[] position)
    {
        this.ID = ID;
        this.name = name;
        this.position = position;
    }
}