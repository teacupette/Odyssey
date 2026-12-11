using System.Text.Json;
namespace Project.Data;

public static class D_StationFetcher
{
    // ------------------------------------------------------------------------
    // The D_EmergencyUnitFetcher class serves to return EmergencyUnit objects by their EmergencyUnitID (which is stored in the .json)
    // Note: If multiple EmergencyUnit objects have the same ID, the one that is first in the .json will be returned
    // ------------------------------------------------------------------------
    static string filename = "../Project.Data/data/stationData.json";
    public static Object[] GetStation(int StationID)
    {
        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }
        
        string SData = File.ReadAllText(filename);

        Object[]? stations = JsonSerializer.Deserialize<Object[]>(SData);

        if (stations == null) { throw new NullJsonException(filename + " is null and was referenced"); }

        return stations;
    }
}