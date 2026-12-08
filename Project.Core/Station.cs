using System.Text.Json.Serialization;

namespace Project.Core;

public class Station : MapObject
{
    [JsonInclude] private DataStation dataStation;

    public Station(DataStation dataStation) : base(dataStation.position)
    {
        this.dataStation = dataStation;
    }
    public string getUnitIDs()
    {
        return string.Join(", ", dataStation.assignedUnitIDs);
        // i hope this works for reading the values from this, it returns the list and i had no idea how else to do this
    }
    public int getStationID()
    {
        return dataStation.ID;
    }

    public DataStation GetDataStation()
    {
        return dataStation;
    }
}