namespace Project.Core;
public interface IDispatcher
{
    void RegisterNewIncident(Incident incident);
    void ViewIncident();
    void SelectIncident(Incident incident);
    void UpdateIncidentStatus(IncidentStatus status);
    void UpdatePriorityLevel(IncidentPriority priority);
    void AssignPriorityLevels(Incident incident, IncidentPriority priority);
    void AllocateUnits(EmergencyUnit unit);

}