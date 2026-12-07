using System.Text.Json;
using Project.Core;
namespace Project.Data;

public static class D_EmergencyUnitFetcher
{
    // ------------------------------------------------------------------------
    // The D_EmergencyUnitFetcher class serves to return EmergencyUnit objects by their EmergencyUnitID (which is stored in the .json)
    // Note: If multiple EmergencyUnit objects have the same ID, the one that is first in the .json will be returned
    // ------------------------------------------------------------------------
    static string filename = "../Project.Data/data/emergencyUnitData.json";
    public static EmergencyUnit GetEmergencyUnit(int EmergencyUnitID)
    {
        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }
        
        string EUData = File.ReadAllText(filename);

        EmergencyUnit[]? emergencyUnits = JsonSerializer.Deserialize<EmergencyUnit[]>(EUData);

        if (emergencyUnits == null) { throw new NullJsonException(filename + " is null and was referenced"); }

        foreach (EmergencyUnit Current in emergencyUnits)
        {
            if (Current.getUnitId() == EmergencyUnitID) { return Current; }
        }
        throw new InvalidIDException(filename + " doesn't contain an Emergency with the requested ID");
    }
}