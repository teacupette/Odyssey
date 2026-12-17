namespace Project.Core;

public enum AvailabilityStatus
{
    Available,
    Unavailable
}
public enum EmergencyUnitType
{
    Ambulance = 0,
    Firetruck = 1,
    FiretruckLadder = 2,
    FiretruckTraffic = 3,
    PoliceCar = 4
}
public enum IncidentPriority
{
    Low,
    Medium,
    High
}
public enum IncidentStatus

{
    Incoming,
    Active,
    Completed
}
public enum IncidentType
{
    Medical = 0,
    Fire = 1,
    Police = 2
}

public enum StationType
{
    Hospital,
    FireStation,
    PoliceStation
}