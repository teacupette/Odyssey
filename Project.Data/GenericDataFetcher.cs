using System.Text.Json;
namespace Project.Data;

public static class D_DataFetcher<T>
{
    // ------------------------------------------------------------------------
    // The DataFetcher class serves to return a list objects of the type <T> by use of the filename
    // Note that file has to be a .Json
    // ------------------------------------------------------------------------
    public static T[] GetArrayOfTFrom(string filename)
    {
        if (!File.Exists(filename)) { throw new JsonDNEException(filename + " doesn't exist"); }

        string IData = File.ReadAllText(filename);
        
        T[]? incidents = JsonSerializer.Deserialize<T[]>(IData);

        if (incidents == null) { throw new NullJsonException(filename + " is null and was referenced"); }

        return incidents;
    }
}