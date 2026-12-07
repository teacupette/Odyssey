using System.Text.Json;
using Project.Core;
namespace Project.Data;

public static class D_StationFetcher
{
    // ------------------------------------------------------------------------
    // The D_EmergencyUnitFetcher class serves to return EmergencyUnit objects by their EmergencyUnitID (which is stored in the .json)
    // Note: If multiple EmergencyUnit objects have the same ID, the one that is first in the .json will be returned
    // ------------------------------------------------------------------------
    static string filename = "../Project.Data/data/stationData.json";
    public static Station GetStation(int StationID)
    {
        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }
        
        string SData = File.ReadAllText(filename);

        Station[]? stations = JsonSerializer.Deserialize<Station[]>(SData);

        if (stations == null) { throw new NullJsonException(filename + " is null and was referenced"); }

        foreach (Station Current in stations)
        {
            if (Current.getStationID() == StationID) { return Current; }
        }
        throw new InvalidIDException(filename + " doesn't contain an Emergency with the requested ID");
    }
}