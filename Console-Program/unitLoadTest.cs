using Project.Core;
using Project.Data;

static class tests
{
    public static void EUTest(int ID)
    {
        Console.WriteLine(D_EmergencyUnitFetcher.GetEmergencyUnit(ID).getUnitId());
        Console.WriteLine(D_EmergencyUnitFetcher.GetEmergencyUnit(ID).GetStatus());
    }
}

