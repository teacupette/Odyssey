using Project.Core;
using Project.Data;

static class tests
{
    public static void EUTest(int ID)
    {
        Console.WriteLine(D_EmergencyUnitFetcher.GetEmergencyUnit(ID).getUnitId());
        Console.WriteLine(D_EmergencyUnitFetcher.GetEmergencyUnit(ID).GetStatus());
    }
    public static void ITest(int ID)
    {
        Console.WriteLine(D_IncidentFetcher.GetIncident(ID).getIncidentId());
        Console.WriteLine(D_IncidentFetcher.GetIncident(ID).getIncidentPriority());
        Console.WriteLine(D_IncidentFetcher.GetIncident(ID).getIncidentStatus());
        Console.WriteLine(D_IncidentFetcher.GetIncident(ID).getIncidentType());
    }
}

