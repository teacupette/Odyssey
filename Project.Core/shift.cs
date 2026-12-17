using static System.Math;
using static System.Random;
using Project.Data;
using System.Dynamic;
namespace Project.Core;

public static class GameLoop
{
    static Random random = new Random();
    static DateTime whenLoadNextIncident;
    static double travelTimeConst = 2.5;
    static double CompletionRestTime = 10;
    static int IncidentsThisShift = 5;
    static readonly int IncidentCount = 17;
    static readonly int EmergencyUnitCount = 10;
    static readonly int StationCount = 3;
    static double incidentStartTimeLowerBound = 10;
    static double incidentStartTimeUpperBound = 40;
    static int ActiveIncidentCount = 0;
    static DateTime StartTime;
    static DateTime[] UnitClocks;
    static DateTime[] IncidentClocks;
    static HashSet<EmergencyUnitType>[] R_IncidentEUSent;
    static IncidentType[] R_IncidentTypeGuess;
    static IncidentPriority[] R_IncidentPriorityGuess;
    static readonly int RP_PenaltyWrongEUSent = 20;
    static readonly int RP_CorrectEUSent = 50;
    static readonly int RP_PenaltyWrongPriorityGuessed = 20;
    static readonly int RP_CorrectPriorityGuessed = 50;
    static readonly int RP_PenaltyWrongTypeGuessed = 50;
    static readonly int RP_CorrectTypeGuessed = 50;
    static bool[] EMSArrived;
    static EmergencyUnit[] emergencyUnits;
    static Station[] stations;
    static Incident[] incidents;
    static Incident[] LiveIncidents;
    static bool runloop = false;
    public static void Init(double traveltimeconst = 2.5, double completionresttime = 10, int incidentsthisshift = 5, double incidentstarttimelowerbound = 15, double incidentstarttimeupperbound = 30)
    {

        travelTimeConst = traveltimeconst;
        CompletionRestTime = completionresttime;
        IncidentsThisShift = incidentsthisshift;
        incidentStartTimeLowerBound = incidentstarttimelowerbound;
        incidentStartTimeUpperBound = incidentstarttimeupperbound;

        ConfigureClocks();

        emergencyUnits = D_DataFetcher<EmergencyUnit>.GetArrayOf("EmergencyUnits");
        stations = D_DataFetcher<Station>.GetArrayOf("Stations");
        incidents = D_DataFetcher<Incident>.GetArrayOf("Incidents");

        EMSArrived = new bool[IncidentsThisShift];
        R_IncidentTypeGuess = new IncidentType[IncidentsThisShift];
        R_IncidentPriorityGuess = new IncidentPriority[IncidentsThisShift];
        R_IncidentEUSent = new HashSet<EmergencyUnitType>[IncidentsThisShift];

        DateTime StartTime = DateTime.UtcNow;

        ConfigureIncidents();

        whenLoadNextIncident = StartTime;

        SetNextIncidentTime(5, 10);

        runloop = true;
    }
    static void ConfigureClocks()
    {
        UnitClocks = new DateTime[EmergencyUnitCount];
        for (int i = 0; i < EmergencyUnitCount; i++) { UnitClocks[i] = DateTime.MinValue; }
        IncidentClocks = new DateTime[IncidentCount];
        for (int i = 0; i < IncidentsThisShift; i++) { IncidentClocks[i] = DateTime.MinValue; }
    }
    static void ConfigureIncidents()
    {
        LiveIncidents = new Incident[IncidentsThisShift];
        HashSet<int> UsedIncidents = new HashSet<int>();
        for (int i = 0; i < IncidentsThisShift; i++)
        {
            while (true)
            {
                int t_rand = random.Next(IncidentCount);
                if (!UsedIncidents.Contains(t_rand))
                {
                    LiveIncidents[i] = incidents[t_rand];
                    LiveIncidents[i].setStatus(IncidentStatus.Incoming);
                    UsedIncidents.Add(t_rand);
                    break;
                }
            }
        }
    }
    public static void UpdateGame()
    {
        if (!runloop) { return; }
        DateTime currentTime = DateTime.UtcNow;
        if (whenLoadNextIncident != DateTime.MinValue && currentTime >= whenLoadNextIncident)
        {
            StartNextIncident();
        }
        for (int i = 0; i < EmergencyUnitCount; i++)
        {
            if (UnitClocks[i] != DateTime.MinValue && UnitClocks[i] >= currentTime)
            {
                emergencyUnits[i].SetStatus(AvailabilityStatus.Available);
                UnitClocks[i] = default;
            }
        }
        for (int i = 0; i < IncidentsThisShift; i++)
        {
            if (IncidentClocks[i] != DateTime.MinValue && IncidentClocks[i] > currentTime)
            {
                EMSArrived[i] = true;
                IncidentClocks[i] = default;
            }
        }
    }
    static void StartNextIncident()
    {
        if (ActiveIncidentCount < IncidentsThisShift)
        {
            SetNextIncidentTime(incidentStartTimeLowerBound, incidentStartTimeUpperBound);
            ActiveIncidentCount++;
        }
        else
        {
            whenLoadNextIncident = default;
        }
    }

    public static DataIncident[] GetActiveIncidents()
    {
        DataIncident[] t_dataIncident = new DataIncident[ActiveIncidentCount];
        for (int i = 0; i < ActiveIncidentCount; i++)
        {
            t_dataIncident[i] = LiveIncidents[i].GetDataIncident();
        }
        return t_dataIncident;
    }
    public static DataEmergencyUnit[] GetEmergencyUnits()
    {
        DataEmergencyUnit[] t_dataEmergencyUnit = new DataEmergencyUnit[EmergencyUnitCount];
        for (int i = 0; i < EmergencyUnitCount; i++)
        {
            t_dataEmergencyUnit[i] = emergencyUnits[i].GetDataEmergencyUnit();
        }
        return t_dataEmergencyUnit;
    }
    public static DataStation[] GetStations()
    {
        DataStation[] t_dataStation = new DataStation[StationCount];
        for (int i = 0; i < StationCount; i++)
        {
            t_dataStation[i] = stations[i].GetDataStation();
        }
        return t_dataStation;
    }
    static void SetNextIncidentTime(double minSec, double maxSec)
    {
        // Default Values JIC
        if (minSec < 0) { minSec = 20; }
        if (maxSec < 0) { maxSec = 20; }
        // Flip values if mistake
        if (minSec > maxSec)
        {
            double t = minSec;
            minSec = maxSec;
            maxSec = t;
        }
        whenLoadNextIncident = whenLoadNextIncident.AddSeconds(random.NextDouble() * (maxSec - minSec) + minSec);
    }


    public static void W_GuessPriority(int incidentIndex, IncidentPriority priority)
    {
        if (incidentIndex >= 0 && incidentIndex < ActiveIncidentCount)
        {
            R_IncidentPriorityGuess[incidentIndex] = priority;
        }
    }

    public static void W_GuessIncidentType(int incidentIndex, IncidentType type)
    {
        if (incidentIndex >= 0 && incidentIndex < ActiveIncidentCount)
        {
            R_IncidentTypeGuess[incidentIndex] = type;
        }
    }

    public static bool W_SendEmergencyUnit(int TargetEmergencyUnitID, int TargetIncidentID)
    {
        if (TargetEmergencyUnitID > 0 && TargetEmergencyUnitID < EmergencyUnitCount && TargetIncidentID > 0 && TargetIncidentID < ActiveIncidentCount)
        {
            if (emergencyUnits[TargetEmergencyUnitID].GetStatus() == AvailabilityStatus.Available && LiveIncidents[TargetIncidentID].getIncidentStatus() == IncidentStatus.Incoming)
            {
                double t_traveltime = CompletionRestTime + travelTimeConst * RouteLength(emergencyUnits[TargetEmergencyUnitID].getPosition(), incidents[TargetIncidentID].getPosition());

                LiveIncidents[TargetIncidentID].setStatus(IncidentStatus.Active);
                IncidentClocks[TargetIncidentID] = DateTime.UtcNow.AddSeconds(t_traveltime);

                emergencyUnits[TargetEmergencyUnitID].SetStatus(AvailabilityStatus.Unavailable);
                UnitClocks[TargetEmergencyUnitID] = DateTime.UtcNow.AddSeconds(2 * t_traveltime);

                R_IncidentEUSent[TargetIncidentID].Add(emergencyUnits[TargetEmergencyUnitID].GetDataEmergencyUnit().emergencyUnitType);
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }
    static double RouteLength(int[] A, int[] B)
    {
        return Math.Abs(A[0] - B[0]) + Math.Abs(A[1] - B[1]);
    }

    public static DataReport? GetReport()
    {
        // Check if all incidents have received help
        if (ActiveIncidentCount != IncidentsThisShift) { return null; }

        // Every element of R_IncidentEUSent must have at least 1 member (it's a set)
        foreach (HashSet<EmergencyUnitType> set in R_IncidentEUSent) { if (set.Count == 0) { return null; } }

        // Check if every incident recieved an emergency unit and has an assigned type & priority
        foreach (Incident incident in LiveIncidents)
        {
            if (incident.getIncidentStatus() != IncidentStatus.Completed) { return null; }
            // WAIT FOR JAKUB THEN FINISH!!!!!!!!!!
        }
        // Getting the report ends the game

        return AssembleReport();
    }
    static DataReport AssembleReport()
    {
        int t_score = 0;
        // REPORT WILL NEED :
        // Correct incident types
        IncidentType[] t_CorrectIncidentTypes = new IncidentType[IncidentsThisShift];
        // Guessed incident types = R_IncidentTypeGuess
        // Correct EU Types
        EmergencyUnitType[] t_CorrectEUTypes = new EmergencyUnitType[IncidentsThisShift];
        // Correct incident priorities
        IncidentPriority[] t_CorrectIncidentPriorities = new IncidentPriority[IncidentsThisShift];
        // Guessed incident priorities = R_IncidentPriorityGuess

        for (int i = 0; i < IncidentsThisShift; i++)
        {
            // Format correct values into arrays for the report
            t_CorrectIncidentTypes[i] = LiveIncidents[i].getIncidentType();
            t_CorrectEUTypes[i] = (EmergencyUnitType)t_CorrectIncidentTypes[i];
            t_CorrectIncidentPriorities[i] = LiveIncidents[i].getIncidentPriority();

            // Compare sent EU to desired
            int t_gotEUright = 0;
            if (R_IncidentEUSent[i].Contains(t_CorrectEUTypes[i]))
            {
                t_score += RP_CorrectEUSent;
                t_gotEUright = 1;
            }
            t_score -= (R_IncidentEUSent[i].Count() - t_gotEUright) * RP_PenaltyWrongEUSent;

            // Compare guessed priority to desired
            int t_prioritydelta = Abs((int)t_CorrectIncidentPriorities[i]) - Abs((int)R_IncidentPriorityGuess[i]);
            if (t_prioritydelta == 0) { t_score += RP_CorrectPriorityGuessed; }
            else { t_score -= t_prioritydelta * RP_PenaltyWrongPriorityGuessed; }

            // Compare guessed type to desired
            if (R_IncidentTypeGuess[i] == t_CorrectIncidentTypes[i]) { t_score += RP_CorrectTypeGuessed; }
            else { t_score -= RP_PenaltyWrongTypeGuessed; }
        }

        return new DataReport(t_score, t_CorrectIncidentTypes, R_IncidentTypeGuess, t_CorrectEUTypes, R_IncidentEUSent, t_CorrectIncidentPriorities, R_IncidentPriorityGuess);
    }
}
