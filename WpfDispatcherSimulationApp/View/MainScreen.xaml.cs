using Project.Core;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using WpfDispatcherSimulationApp.View.UserControls;

namespace WpfDispatcherSimulationApp.View
{
    /// <summary>
    /// Interaction logic for MainScreen.xaml
    /// </summary>
    public partial class MainScreen : UserControl
    {
        public event RoutedEventHandler? ExitPressed;

        Dispatcher dispatcher = new Dispatcher(1, "Test"); //Demo dispatcher, neets to be reworkt!

        public MainScreen()
        {
            InitializeComponent();

            var incidentViewer = new SelectedObjectView(SelectedIncidentMenuText);
            incidentViewer.SelectedIncidentTextChanged += SelectedIncidentChanged;

            SelectableListObjectUniq<DataIncident>.setObjectViewer(incidentViewer);
            SelectableListObjectUniq<DataStation>.setObjectViewer(objectView);
            SelectableListObjectUniq<DataEmergencyUnit>.setObjectViewer(objectView);
            /*
            IncidentList.addNewObject(new SelectableListObjectUniq<Incident>("Incident 1", "fire_icon.png"));
            IncidentList.addNewObject(new SelectableListObjectUniq<Incident>("Incident 2", "fire_icon.png"));
            IncidentList.addNewObject(new SelectableListObjectUniq<Incident>("Incident 3", "fire_icon.png"));
            IncidentList.addNewObject(new SelectableListObjectUniq<Incident>("Incident 4", "fire_icon.png"));

            StationList.addNewObject(new SelectableListObjectUniq<Station>("Fire Station 1", "fire_station.png"));
            StationList.addNewObject(new SelectableListObjectUniq<Station>("Fire Station 2", "fire_station.png"));
            StationList.addNewObject(new SelectableListObjectUniq<Station>("Hospital 1", "hospital.png"));

            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("FireTruck 1", "fire_truck_16x16.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("FireTruck 2", "fire_truck_16x16.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("FireTruck 3", "fire_truck_16x16.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("FireTruck 4", "fire_truck_16x16.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("FireTruck 5", "fire_truck_16x16.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("FireTruck 6", "fire_truck_16x16.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("Ambulance 1", "ambulance.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("Ambulance 2", "ambulance.png"));
            UnitList.addNewObject(new SelectableListObjectUniq<EmergencyUnit>("Ambulance 3", "ambulance.png"));*/
            LoadDataToList(new DataIncident(1, "Incident 1", [1, 3], "Call dadwagwaq", ""));
            LoadDataToList(new DataIncident(1, "Incident 131", [1, 3], "Call dadwagwaq", ""));
            LoadDataToList(new DataIncident(1, "Incident 1315", [1, 3], "Call dadwagwaq", ""));


            CallTranscricpt.Text = "Operator: “112, what’s your emergency?” \r\n    • Caller: “My shop’s fire alarm has gone off. The address is Perlegade 67.” \r\n    • Operator: “What’s your phone number, in case we get cut off?” \r\n    • Operator: “Are you at the shop now, or is anyone there?” \r\n    • Caller: “No, I’m at home, far away. I just got an alarm notification on my phone.” \r\n    • Operator: “Do you know of any smoke, fire, or smell, or has anyone nearby reported anything?” \r\n    • Caller: “No, I only know the alarm has been triggered.” \r\n    • Operator: “Is the building more than one floor, and is it connected to other buildings or homes?” \r\n    • Caller: “No, only ground floor, and it stands alone.” \r\n    • Operator: “What’s the name of the shop, and your name?” \r\n    • Caller: “Alberts Bageri. Albert Mikkelsen.” \r\n    • Operator: “Is there anything dangerous inside, like gas, ovens that might be on, or other hazards?” \r\n    • Caller: “There are gas ovens, but they should be off at night.” \r\n    • Operator: “Has this alarm gone off falsely before?” \r\n    • Caller: “No, definitely not.” \r\n    • Operator: “Can the fire service access the building, or does someone need to bring a key?” \r\n    • Caller: “There’s a key box by the front door. I can also drive over.” \r\n    • Operator: “Please don’t go inside if you arrive before us. Wait outside and stay reachable on this number. We are sending help now.”";
        }

        private void LoadDataToList(DataObject data)
        {
            switch (data)
            {
                case DataIncident incidentData: 
                    IncidentList.addNewObject(new SelectableListObjectUniq<DataIncident>(incidentData, "fire_icon.png")); //missing Incident Textrure System
                    break;
                case DataEmergencyUnit emergencyUnitData: 
                    StationList.addNewObject(new SelectableListObjectUniq<DataEmergencyUnit>(emergencyUnitData, AssetTranslator.getAssetPath(emergencyUnitData.emergencyUnitType)));                   
                    break;
                case DataStation stationData: 
                    IncidentList.addNewObject(new SelectableListObjectUniq<DataStation>(stationData, AssetTranslator.getAssetPath(stationData.stationType))); 
                    break;
                default:
                    throw new Exception("Unknowen Data Object");
            }
        }

        private void SelectedIncidentChanged(object? sender, EventArgs e)
        {

        }
        
        private void ScaleMap_Click(object sender, RoutedEventArgs e)
        {
            mapDisplay.ScaleMap();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            ExitPressed?.Invoke(this, new RoutedEventArgs());
        }









    }
}
