namespace Project.Core;

public enum AvailabilityStatus
{
    Available,
    OnRoute,
    OnScene,
    Returning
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
    FireLadder,
    FireTraffic,
    Police
}
public enum StationType
{
    Hospital,
    FireStation,
    PoliceStation
}