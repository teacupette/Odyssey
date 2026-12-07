using System.Text.Json;
using Project.Core;
namespace Project.Data;

public static class D_IncidentCreator
{
    // ------------------------------------------------------------------------
    // The D_EmergencyUnitFetcher class serves to return EmergencyUnit objects by their EmergencyUnitID (which is stored in the .json)
    // Note: If multiple EmergencyUnit objects have the same ID, the one that is first in the .json will be returned
    // ------------------------------------------------------------------------
    static string EUfilename = "../Project.Data/data/emergencyUnitData.json";
    static string Ifilename = "../Project.Data/data/incidentData.json";
    public static void MakeEmergencyUnitJson(EmergencyUnit[] incidents)
    {
        string jsonString = JsonSerializer.Serialize(incidents);
        File.WriteAllText(EUfilename, jsonString);
    }
    public static void MakeIncidentJson(Incident[] incidents)
    {
        string jsonString = JsonSerializer.Serialize(incidents);
        File.WriteAllText(Ifilename, jsonString);
    }
}