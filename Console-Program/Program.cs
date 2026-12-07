using Project.Core;
using static System.Math;
using static System.Random;
using Project.Data;
using System.Dynamic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security;





//Random Class Object
Random randomiser = new Random();

//Incident Data Class
D_IncidentFetcher d_IncidentFetcher = new D_IncidentFetcher();


// START THE WPF MAP THINGY

/*Dispatcher dispatcher = new Dispatcher(1, "Test");*/


HashSet<int> LoadedIncidents = new HashSet<int>();
DateTime whenLoadNextIncident;


int IncidentsThisShift = 5;
int incidentIDCap = 17;
int EmergencyUnitIDCap = 10;
int StationIDCap = 10;
int incidentStartTimeLowerBound = 10;
int incidentStartTimeUpperBound = 40;
EmergencyUnit[] emergencyUnits = new EmergencyUnit[EmergencyUnitIDCap];
for (int i = 1; i < EmergencyUnitIDCap; i++)
{
    emergencyUnits[i] = D_EmergencyUnitFetcher.GetEmergencyUnit(i);
}
Station[] stations = new Station[StationIDCap];
for (int i = 1; i < StationIDCap; i++)
{
    stations[i] = D_StationFetcher.GetStation(i);
}
Incident[]? incidents = new Incident[IncidentsThisShift];
int incidentArrayIDTracker = 0;

// FOR REPORT:
bool[] R_IncidentTypeMatch = new bool[IncidentsThisShift];
int[] R_IncidentPriorityDelta = new int[IncidentsThisShift];

SetNextIncidentTime(5,10);
void UpdateGame()
{
    DateTime currentTime = DateTime.UtcNow;
    if (currentTime >= whenLoadNextIncident)
    {
        StartRandomIncident();
    }
}
void StartRandomIncident()
{
    if (LoadedIncidents.Count<IncidentsThisShift)
    {
        int t_rand = randomiser.Next(1,incidentIDCap);
        if (!LoadedIncidents.Contains(t_rand))
        {
            LoadIncident(t_rand);
            SetNextIncidentTime(incidentStartTimeLowerBound,incidentStartTimeUpperBound);
        }
        else
        {
            StartRandomIncident();
        }
    }
}
void SetNextIncidentTime(int minSec, int maxSec)
{
    whenLoadNextIncident = DateTime.UtcNow.AddSeconds(randomiser.Next(minSec,maxSec));
}
void LoadIncident(int IncidentID)
{
    incidents[incidentArrayIDTracker] = d_IncidentFetcher.GetIncident(IncidentID);
    incidentArrayIDTracker++;
    // SEND INCIDENT OBJECT TO FRONT END
}
void W_GuessPriority(int incidentIndex, IncidentPriority priority)
{
    IncidentPriority t_correctpriority = incidents[incidentIndex].getIncidentPriority();
    R_IncidentPriorityDelta[incidentIndex] = Math.Abs((int)t_correctpriority - (int)priority);
    // MAKE REPORTING FEATURE
}
void W_GuessIncidentType(int incidentIndex, IncidentType type)
{
    IncidentType t_correcttype = incidents[incidentIndex].getIncidentType();
    R_IncidentTypeMatch[incidentIndex] = t_correcttype==type;
}
void W_SendEmergencyUnit(int TargetEmergencyUnitID, int TargetIncidentID)
{
    
}





