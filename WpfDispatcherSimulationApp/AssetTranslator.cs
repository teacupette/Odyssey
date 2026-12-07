using Project.Core;

namespace WpfDispatcherSimulationApp;

internal static class AssetTranslator
{
    internal static string getAssetPath(EmergencyUnitType emergencyUnitType)
    {
        switch (emergencyUnitType)
        {
            case EmergencyUnitType.Ambulance:
                return "ambulance.png";
            case EmergencyUnitType.Firetruck:
                return "fire_truck_16x16.png";
            case EmergencyUnitType.FiretruckLadder:
                return "fire_truck_16x16.png"; //missing
            case EmergencyUnitType.FiretruckTraffic:
                return "fire_truck_16x16.png"; //missing
            case EmergencyUnitType.PoliceCar:
                return "fire_truck_16x16.png"; //missing
            default:
                throw new Exception("Invalid Enum in Translation");
        }
    }
    internal static string getAssetPath(StationType stationType)
    {
        switch (stationType)
        {
            case StationType.Hospital:
                return "hospital.png";
            case StationType.FireStation:
                return "fire_station.png";
            case StationType.PoliceStation:
                return "fire_station.png"; //missing
            default:
                throw new Exception("Invalid Enum in Translation");
        }
    }

    internal static string getAssetPath(IncidentType incidentType)
    {
        return "fire_icon.png"; //missing Incident Textures / Texture-System
    }
}