namespace Project.Core;

public enum AvailabilityStatus
{
    Available,
    Unavailable
}
public enum EmergencyUnitType
{
    Ambulance,
    Firetruck,
    FiretruckLadder,
    FiretruckTraffic,
    PoliceCar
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
    Medical,
    Fire,
    Police
}

public enum StationType
{
    Hospital,
    FireStation,
    PoliceStation
}