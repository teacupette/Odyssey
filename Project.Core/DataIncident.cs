using Project.Core;

public class DataIncident : DataObject
{
    // FRONT LAYER DOESN'T NEED THIS INFO
    //private IncidentType incidentType;
    //private IncidentStatus incidentStatus;
    //private IncidentPriority incidentPriority;
    public string call { get; private set; }
    public string description { get; private set; }
    public DataIncident(int ID, string name, int[] position, string call, string description) : base(ID,name,position)
    {
        this.call = call;
        this.description = description;
    }
}