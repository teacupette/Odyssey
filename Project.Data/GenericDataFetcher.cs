using System.Text.Json;
namespace Project.Data;

public static class D_DataFetcher<T>
{
    // ------------------------------------------------------------------------
    // The DataFetcher class serves to return a list objects of the type <T> by use of the filename
    // Note that file has to be a .Json
    // ------------------------------------------------------------------------

    private readonly static Dictionary<string, string> filePaths = new Dictionary<string, string>
    {
        {"Incidents","../Project.Data/data/incidentData.json"},
        {"Stations","../Project.Data/data/stationData.json"},
        {"EmergencyUnits","../Project.Data/data/emergencyUnitData.json"}
    };
    public static T[] GetArrayOf(string name)
    {
        if (!filePaths.ContainsKey(name)) { throw new JsonInvalidTypeException(name + " is not a valid type"); }
        string filename = filePaths[name];

        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }

        string IData = File.ReadAllText(filename);

        T[]? incidents = JsonSerializer.Deserialize<T[]>(IData);

        if (incidents == null) { throw new JsonNullException(filename + " is null and was referenced"); }

        return incidents;
    }
}