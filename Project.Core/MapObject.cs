using System.Text.Json.Serialization;
namespace Project.Core;

public abstract class MapObject
{
    [JsonInclude] protected int[] position = new int[2]; //Just 2D

    static int count = 0;

    public MapObject(int[] position)
    {
        count++;

        this.position = position;

    }

    public static int getCount()
    {
        return count;
    }

    public int[] getPosition()
    {
        return position;
    }
}
