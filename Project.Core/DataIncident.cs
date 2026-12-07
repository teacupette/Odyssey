using Project.Core;

public class DataIncident : DataObject
{
    // FRONT LAYER DOESN'T NEED THIS INFO
    //private IncidentType incidentType;
    //private IncidentStatus incidentStatus;
    //private IncidentPriority incidentPriority;
    private string call;
    private string description;
    public DataIncident(int ID, string name, int[] position, string call, string description) : base(ID,name,position)
    {
        this.call = call;
        this.description = description;
    }
}