using static System.Math;
using static System.Random;
using Project.Data;
namespace Project.Core;

public static class GameLoop
{
    static Random random = new Random();

    static DateTime StartTime;
    static DateTime whenLoadNextIncident;
    static DateTime[] UnitClocks;
    static DateTime[] IncidentClocks;


    static int IncidentCount;
    static int EmergencyUnitCount;
    static int StationCount;


    // Constants for the score system
    const int RP_PenaltyWrongEUSent = 20;
    const int RP_CorrectEUSent = 50;
    const int RP_PenaltyWrongPriorityGuessed = 20;
    const int RP_CorrectPriorityGuessed = 50;
    const int RP_PenaltyWrongTypeGuessed = 50;
    const int RP_CorrectTypeGuessed = 50;


    // Settings the player can change, remap defaults in Init()
    static double travelTimeConst;
    static double CompletionRestTime;
    static int IncidentsThisShift;
    static double incidentStartTimeLowerBound;
    static double incidentStartTimeUpperBound;


    // Tracking player inputs
    static HashSet<EmergencyUnitType>[] R_IncidentEUSent;
    static IncidentType[] R_IncidentTypeGuess;
    static IncidentPriority[] R_IncidentPriorityGuess;


    // Has each incident received help from a vehicle
    static bool[] EMSArrived;

    static int ActiveIncidentCount;
    static EmergencyUnit[] emergencyUnits;
    static Station[] stations;
    static Incident[] incidents;

    static Incident[] LiveIncidents;

    static bool isInitialised = false;
    public static void Init
    (
        double traveltimeconst = 2.5,
        double completionresttime = 10,
        int incidentsthisshift = 5,
        double incidentstarttimelowerbound = 15,
        double incidentstarttimeupperbound = 30
    )
    {
        if (traveltimeconst < 0) { traveltimeconst = 0; }
        if (completionresttime < 0) { completionresttime = 0; }
        if (incidentsthisshift < 1) { incidentsthisshift = 1; }
        if (incidentstarttimelowerbound < 0) { incidentstarttimelowerbound = 0; }
        if (incidentstarttimeupperbound < 0) { incidentstarttimeupperbound = 0; }

        travelTimeConst = traveltimeconst;
        CompletionRestTime = completionresttime;
        IncidentsThisShift = incidentsthisshift;
        incidentStartTimeLowerBound = incidentstarttimelowerbound;
        incidentStartTimeUpperBound = incidentstarttimeupperbound;

        emergencyUnits = D_DataFetcher<EmergencyUnit>.GetArrayOf("EmergencyUnits");
        stations = D_DataFetcher<Station>.GetArrayOf("Stations");
        incidents = D_DataFetcher<Incident>.GetArrayOf("Incidents");

        EmergencyUnitCount = emergencyUnits.Length;
        StationCount = stations.Length;
        IncidentCount = incidents.Length;

        ActiveIncidentCount = 0;
        ConfigureIncidents();

        EMSArrived = new bool[IncidentsThisShift];
        R_IncidentTypeGuess = new IncidentType[IncidentsThisShift];
        R_IncidentPriorityGuess = new IncidentPriority[IncidentsThisShift];
        R_IncidentEUSent = new HashSet<EmergencyUnitType>[IncidentsThisShift];

        ////// Made with AI (by Marc), fixed a crash related to unit asignment, idk why, i need to look in to it but i wanna go back to bed, sorry
        for (int i = 0; i < IncidentsThisShift; i++)
        {
            R_IncidentEUSent[i] = new HashSet<EmergencyUnitType>();
        }
        //////

        StartTime = DateTime.UtcNow;
        ConfigureClocks();
        whenLoadNextIncident = StartTime;
        SetNextIncidentTime(5, 10);


        isInitialised = true;
    }

    static void ConfigureClocks()
    {
        UnitClocks = new DateTime[EmergencyUnitCount];
        for (int i = 0; i < EmergencyUnitCount; i++) { UnitClocks[i] = DateTime.MinValue; }
        IncidentClocks = new DateTime[IncidentsThisShift];
        for (int i = 0; i < IncidentsThisShift; i++) { IncidentClocks[i] = DateTime.MinValue; }
    }

    static void ConfigureIncidents()
    {
        if (IncidentsThisShift > IncidentCount) { IncidentsThisShift = IncidentCount; }

        // Create an array of random non-repeating incidents with the desired size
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

    static void SetNextIncidentTime(double minSec = 20, double maxSec = 20)
    {
        if (minSec < 0) { minSec = 20; }
        if (maxSec < 0) { maxSec = 20; }

        if (minSec > maxSec)
        {
            double t = minSec;
            minSec = maxSec;
            maxSec = t;
        }
        // See mathematical explanation in documentation
        whenLoadNextIncident = whenLoadNextIncident.AddSeconds(random.NextDouble() * (maxSec - minSec) + minSec);
    }


    public static DataIncident[] GetActiveIncidents()
    {
        DataIncident[] t_dataIncident = new DataIncident[ActiveIncidentCount];
        for (int i = 0; i < ActiveIncidentCount; i++)
        {
            t_dataIncident[i] = LiveIncidents[i].GetDataIncident();
            t_dataIncident[i].status = LiveIncidents[i].getIncidentStatus();
        }
        return t_dataIncident;
    }
    public static DataEmergencyUnit[] GetEmergencyUnits()
    {
        
        DataEmergencyUnit[] t_dataEmergencyUnit = new DataEmergencyUnit[EmergencyUnitCount];
        for(int i = 0; i < EmergencyUnitCount; i++)
        {
            DataEmergencyUnit obj = new DataEmergencyUnit(emergencyUnits[i].GetDataEmergencyUnit().name,emergencyUnits[i].GetDataEmergencyUnit().emergencyUnitType, emergencyUnits[i].GetDataEmergencyUnit().position);
            obj.SetStatus(emergencyUnits[i].GetStatus());
            t_dataEmergencyUnit[i] = obj;
        }
        
        return t_dataEmergencyUnit;
    }
    public static DataStation[] GetStations()
    {
        DataStation[] t_dataStation = new DataStation[StationCount];
        for (int i = 0; i < StationCount; i++) { t_dataStation[i] = stations[i].GetDataStation(); }
        return t_dataStation;
    }



    public static void UpdateGame()
    {
        if (!isInitialised) { return; }
        UpdateTimeEvents();
        CheckIncidentCompletion();

    }
    static void UpdateTimeEvents()
    {
        DateTime currentTime = DateTime.UtcNow;
        if (whenLoadNextIncident != DateTime.MinValue && currentTime >= whenLoadNextIncident) { StartNextIncident(); }

        for (int i = 0; i < EmergencyUnitCount; i++)
        {
            if (UnitClocks[i] != DateTime.MinValue && UnitClocks[i] <= currentTime)
            {
                emergencyUnits[i].SetStatus(AvailabilityStatus.Available);
                UnitClocks[i] = DateTime.MinValue;
            }
        }
        for (int i = 0; i < IncidentsThisShift; i++)
        {
            if (IncidentClocks[i] != DateTime.MinValue && IncidentClocks[i] < currentTime)
            {
                EMSArrived[i] = true;
                IncidentClocks[i] = DateTime.MinValue;
            }
        }
    }

    static void CheckIncidentCompletion()
    {
        for (int i = 0; i < ActiveIncidentCount; i++)
        {
            if
            (EMSArrived[i] &&
            R_IncidentPriorityGuess[i] != IncidentPriority.Unassigned &&
            R_IncidentTypeGuess[i] != IncidentType.Unassigned
            )
            {
                LiveIncidents[i].setStatus(IncidentStatus.Completed);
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
        else { whenLoadNextIncident = default; }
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
        if
        (
            TargetEmergencyUnitID >= 0 && TargetEmergencyUnitID < EmergencyUnitCount &&
            TargetIncidentID >= 0 && TargetIncidentID < ActiveIncidentCount
        )
        {
            if
            (
                emergencyUnits[TargetEmergencyUnitID].GetStatus() == AvailabilityStatus.Available &&
                LiveIncidents[TargetIncidentID].getIncidentStatus() != IncidentStatus.Completed
            )
            {
                double t_traveltime = CompletionRestTime + travelTimeConst * RouteLength(emergencyUnits[TargetEmergencyUnitID].GetDataEmergencyUnit().position, LiveIncidents[TargetIncidentID].GetDataIncident().position);

                LiveIncidents[TargetIncidentID].setStatus(IncidentStatus.Active);
                emergencyUnits[TargetEmergencyUnitID].SetStatus(AvailabilityStatus.Unavailable);

                IncidentClocks[TargetIncidentID] = DateTime.UtcNow.AddSeconds(t_traveltime);
                UnitClocks[TargetEmergencyUnitID] = DateTime.UtcNow.AddSeconds(2 * t_traveltime);

                R_IncidentEUSent[TargetIncidentID].Add(emergencyUnits[TargetEmergencyUnitID].GetDataEmergencyUnit().emergencyUnitType);
                return true;
            }
        }
        return false;
    }

    static double RouteLength(int[] A, int[] B)
    {
        return Math.Abs(A[0] - B[0]) + Math.Abs(A[1] - B[1]);
    }


    public static DataReport? GetReport()
    {
        if (ActiveIncidentCount != IncidentsThisShift) { return null; }

        foreach (bool HasArrived in EMSArrived)
        { if (!HasArrived) { return null; } }

        foreach (HashSet<EmergencyUnitType> set in R_IncidentEUSent)
        { if (set.Count == 0) { return null; } }

        // Check if every incident recieved an emergency unit and has an assigned type & priority
        foreach (Incident incident in LiveIncidents)
        {
            if (incident.getIncidentStatus() != IncidentStatus.Completed) { return null; }
        }
        if (R_IncidentPriorityGuess.Contains(IncidentPriority.Unassigned)) { return null; }
        if (R_IncidentTypeGuess.Contains(IncidentType.Unassigned)) { return null; }

        // Getting the report ends the game
        isInitialised = false;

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

        return new DataReport
        (
            t_score,
            t_CorrectIncidentTypes,
            R_IncidentTypeGuess,
            t_CorrectEUTypes,
            R_IncidentEUSent,
            t_CorrectIncidentPriorities,
            R_IncidentPriorityGuess,
            StartTime,
            DateTime.UtcNow
        );
    }
}
