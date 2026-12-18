using System.Text.Json.Serialization;

namespace Project.Core;

public class Station : MapObject
{
    [JsonInclude] private DataStation dataStation;

    public Station(DataStation dataStation) : base(dataStation.position)
    {
        this.dataStation = dataStation;
    }

    public DataStation GetDataStation()
    {
        return dataStation;
    }
}