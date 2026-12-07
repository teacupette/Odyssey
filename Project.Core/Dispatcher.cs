namespace Project.Core;
//Dispatcher class

public class Dispatcher
{
    
    
    private List<Incident> incidents = new List<Incident>(); //array for all the incidents; new variable for max incidents 
    //at once which could originate in the incident class itself
    public List<Incident> getIncidents  //here to show all incidents and their data
    {
        get {return incidents;}
        set {incidents = value;}
    }
    public int id{get; private set;}
    private string name{get; set;}
    private Incident? selectedIncident;
    public Dispatcher(int id, string name)
    {
        this.id = id;
        this.name = name;
    }

    public void RegisterNewIncident(Incident incident)
    {
        incidents.Add(incident); 
    }

    public void ViewIncident() //this should have an input something like selectedIncident or something in the future but rn it should give back all information of the incident
    {
        
    }

    public void SelectIncident(Incident incident)
    {
        this.selectedIncident = incident;
    }

    public void UpdateIncidentStatus(IncidentStatus status) 
    {
        if (this.selectedIncident == null)
        {
            throw new Exception("No incident selected.");
        }
        this.selectedIncident.updateStatus(status);
    }

    public void UpdatePriorityLevel(IncidentPriority priority) 
    {
        if (this.selectedIncident == null)
        {
            throw new Exception("No incident selected.");
        }
        this.selectedIncident.updatePriority(priority);

    }

    public void AssignPriorityLevels(Incident incident, IncidentPriority priority)
    {
        incident.updatePriority(priority);
    }

    public void AllocateUnits(EmergencyUnit unit) //have to work on the algorithm to check the allocated units
    {
        if (this.selectedIncident == null)
        {
            throw new Exception("No incident selected.");
        }

        unit.setAssignedIncident(this.selectedIncident);
    }
}