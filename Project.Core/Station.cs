using System.Text.Json.Serialization;

namespace Project.Core;

internal class Station
{
    [JsonInclude] private DataStation dataStation;

    public Station(DataStation dataStation) 
    {
        this.dataStation = dataStation;
    }

    public DataStation GetDataStation()
    {
        return dataStation;
    }
}