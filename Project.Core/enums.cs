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
    PoliceCar = 3
}
public enum IncidentPriority
{
    Unassigned = 0,
    Low = 1,
    Medium = 2,
    High = 3,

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