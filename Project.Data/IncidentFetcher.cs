using System.Text.Json;
using Project.Core;
namespace Project.Data;

public static class D_IncidentFetcher
{
    // ------------------------------------------------------------------------
    // The D_IncidentFetcher class serves to return Incident objects by their IncidentID (which is stored in the .json)
    // Note: If multiple Incident objects have the same ID, the one that is first in the .json will be returned
    // ------------------------------------------------------------------------
    static string filename = "../Project.Data/data/incidentData.json";
    public static Incident GetIncident(int IncidentID)
    {
        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }

        string IData = File.ReadAllText(filename);

        Incident[]? incidents = JsonSerializer.Deserialize<Incident[]>(IData);

        if (incidents == null) { throw new NullJsonException(filename + " is null and was referenced"); }

        foreach (Incident Current in incidents)
        {
            if (Current.getIncidentId() == IncidentID) { return Current; }
        }
        throw new InvalidIDException(filename + " doesn't contain an Incident with the requested ID");
    }
}