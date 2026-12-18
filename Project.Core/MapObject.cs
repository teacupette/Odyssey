using System.Text.Json.Serialization;
namespace Project.Core;

public abstract class MapObject
{
    [JsonInclude] protected int[] position = new int[2]; //Just 2D

    public MapObject(int[] position) { this.position = position; }

    public int[] getPosition() { return position; }
}
