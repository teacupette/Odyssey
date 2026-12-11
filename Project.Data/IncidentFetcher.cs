using System.Text.Json;
namespace Project.Data;

public static class D_IncidentFetcher
{
    // ------------------------------------------------------------------------
    // The D_IncidentFetcher class serves to return Incident objects by their IncidentID (which is stored in the .json)
    // Note: If multiple Incident objects have the same ID, the one that is first in the .json will be returned
    // ------------------------------------------------------------------------
    static string filename = "../Project.Data/data/incidentData.json";
    public static Object[] GetIncident(int IncidentID)
    {
        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }

        string IData = File.ReadAllText(filename);

        Object[]? incidents = JsonSerializer.Deserialize<Object[]>(IData);

        if (incidents == null) { throw new NullJsonException(filename + " is null and was referenced"); }

        return incidents;
    }
}