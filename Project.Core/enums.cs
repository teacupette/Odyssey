namespace Project.Core;

public enum AvailabilityStatus
{
    Available,
    Unavailable
}
public enum EmergencyUnitType
{
    Ambulance = 1,
    Firetruck = 2,
    FiretruckLadder = 4,
    FiretruckTraffic = 5,
    PoliceCar = 3
}
public enum IncidentPriority
{
    Unassigned = 0,
    Low,
    Medium,
    High,

}
public enum IncidentStatus

{
    Incoming,
    Active,
    Completed
}
public enum IncidentType
{
    Unassigned = 0,
    Medical = 1,
    Fire = 2,
    Police = 3
}

public enum StationType
{
    Hospital,
    FireStation,
    PoliceStation
}