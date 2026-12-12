using Project.Core;
using Project.Data;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using WpfDispatcherSimulationApp.View.UserControls;

namespace WpfDispatcherSimulationApp
{
    /// <summary>
    /// Interaction logic for MainScreen.xaml
    /// </summary>
    public partial class MainScreen : UserControl
    {
        public event RoutedEventHandler? ExitPressed;

        public MainScreen()
        {
            InitializeComponent();

            var incidentViewer = new SelectedObjectView(SelectedIncidentMenuText);
            incidentViewer.SelectedIncidentTextChanged += SelectedIncidentChanged;

            SelectableListObjectUniq<DataIncident>.setObjectViewer(incidentViewer);
            SelectableListObjectUniq<DataStation>.setObjectViewer(objectView);
            SelectableListObjectUniq<DataEmergencyUnit>.setObjectViewer(objectView);

            GameLoop.Init();
            //Loading Data Test

            try
            {
                foreach (DataEmergencyUnit dataEmergencyUnit in GameLoop.GetEmergencyUnits())
                {
                    LoadDataToList(dataEmergencyUnit);
                }
                foreach (DataStation dataStation in GameLoop.GetStations())
                {
                    LoadDataToList(dataStation);
                }
                /*
                for (int i = 1; i <= 17; i++)
                {
                    LoadDataToList(D_IncidentFetcher.GetIncident(i).GetDataIncident());
                }

                for (int i = 1; i <= 10; i++)
                {
                    LoadDataToList(D_EmergencyUnitFetcher.GetEmergencyUnit(i).GetDataEmergencyUnit());
                }

                for (int i = 1; i <= 3; i++)
                {
                    LoadDataToList(D_StationFetcher.GetStation(i).GetDataStation());
                }
                */
            }
            catch
            {
                MessageBox.Show(
                    $"The Execution dir might be wrong. \n Current dir: {Environment.CurrentDirectory}",
                    "Loading Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }


            CallTranscricpt.Text = $"Please Select an Incident";
        }

        private void LoadDataToList(DataObject data)
        {
            switch (data)
            {
                case DataIncident incidentData:
                    IncidentList.addNewObject(new SelectableListObjectUniq<DataIncident>(incidentData, "fire_icon.png")); //missing Incident Textrure System
                    break;
                case DataEmergencyUnit emergencyUnitData:
                    UnitList.addNewObject(new SelectableListObjectUniq<DataEmergencyUnit>(emergencyUnitData, AssetTranslator.getAssetPath(emergencyUnitData.emergencyUnitType)));
                    break;
                case DataStation stationData:
                    StationList.addNewObject(new SelectableListObjectUniq<DataStation>(stationData, AssetTranslator.getAssetPath(stationData.stationType)));
                    break;
                default:
                    throw new Exception("Unknowen Data Object");
            }
        }

        private void SelectedIncidentChanged(object? sender, EventArgs e)
        {
            if (!(sender is SelectableListObjectUniq<DataIncident> incident)) return;
            CallTranscricpt.Text = incident.dataIncident!.call;

            IncidentControlPanel.ChangeIncident(incident.dataIncident!);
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
