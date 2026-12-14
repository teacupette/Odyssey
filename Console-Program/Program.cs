using Project.Core;
using static System.Math;
using static System.Random;
using System.Dynamic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Net;

/*
tests.EUTest(2);
tests.ITest(2);
tests.STest(2);
*/



// **************** SETTINGS FIELD ***********************
double travelTimeConst = 2.5; //How long units take to travel a certain distance
double CompletionRestTime = 10;
int IncidentsThisShift = 5;
int incidentStartTimeLowerBound = 10; //Min. time for an incident to take place
int incidentStartTimeUpperBound = 40; //Max. time for an incident to take place
// ************** END SETTINGS FIELD *********************



bool ingame = false;
string[] mri;
DataEmergencyUnit[] emergencyUnits;
DataStation[] stations;
DataIncident[] incidents;

void Termin(string InputLine = "T:\\> ")
{
    Console.Write(InputLine);
    string? input = Console.ReadLine();
    if (input == null)
    {
        mri = ["InvalidInput"];
    }
    else
    {
        input.ToLower();
        mri = input.Split(' ');
    }

    if (mri[0] == "quit") { Environment.Exit(0); }

    if (ingame)
    {
        switch (mri[0])
        {
            case "help":
                GameHelp(mri);
                break;

            case "list":
            case "l":
                ListType(mri);
                break;

            case "set":
            case "s":
                GuessHandler(mri);
                break;

            case "assign":
            case "a":
                AssignUnit(mri);
                break;

            default:
                InvalidCommand(mri);
                break;
        }
    }
    else
    {
        switch (mri[0])
        {
            case "start":
                IntroStartGame();
                break;

            case "help":
                IntroHelp(mri);
                break;

            case "settings":
            case "s":
                IntroSettings(mri);
                break;

            default:
                InvalidCommand(mri);
                break;
        }
    }
}



void MainLoop()
{
    Termin();
}
while (true)
{
    MainLoop();
}

void GetIncidents()
{
    // incidents will be periodically
    // GOAL : assure that new incidents are loaded to incidents[]
    // GOAL : assure that already saved data is not overwritten

}

void InvalidCommand(string[] args)
{
    // this method is ran when the input fits no category
    // GOAL : Print that the user has given an invalid cmd, maybe typo check    

}

void IntroHelp(string[] args)
{
    // intro cmd
    // First element will be "help"
    // GOAL : Print short manual on how to use all Intro commands (start, help, settings, quit)
    // GOAL : Print detailed instructions on a certain intro command if specified
    // GOAL : Note that GameHelp handles actual functionality in the game loop and is ran when running "help" when the game is active

}

void GameHelp(string[] args)
{
    // live cmd
    // First element will be "help"
    // GOAL : Print manual on how to use all non-intro (live) commands
    // GOAL : Print detailed instructions on a certain live command if specified
}

void ListType(string[] args)
{
    // live cmd
    // First element will be "list" or "l"
    // the correct aliases for the types are : (emergencyunits, units, u) or (stations, s) or (incidents, i)
    // GOAL : Print list of all desired properties (IDs and Names ARE A MUST) of the desired type (try to make them uniform length so it makes a nice table)

}

void IntroStartGame()
{
    // intro cmd
    // MISSING BACK END IMPLEMENTATION (IMPOSSIBLE AS OF NOW)
    // ingame = true; is provisional for debugging but it will be contained
    // GOAL : run GameLoop.Init() with the desired settings and then go to the game loop on the front end aswell.

    GameLoop.Init();
    emergencyUnits = GameLoop.GetEmergencyUnits();
    stations = GameLoop.GetStations();
    incidents = new DataIncident[IncidentsThisShift];
    ingame = true;

}

void AssignUnit(string[] args)
{
    // live cmd
    // First element will be "assign" or "a"
    // GOAL : Validate input & availability of unit
    // GOAL : use GameLoop.W_SendEmergencyUnit() to assign units to incidents (it returns true if the move is successful) ((the back end also validates))
    // GOAL : Mark unit as Unavailable for the esimated time
    // GOAL : Print an estimate of how long it will take to get there (you have access to positions of both objs, multiply by travelTimeConst)
    // HINT : Math.Abs(A[0] - B[0]) + Math.Abs(A[1] - B[1])
    // RECOMMENDATION : Take input of the form;
    //     1                 2                      3
    //  (assign)   (id or name of unit) (id or name of incident)

}

void GuessHandler(string[] args)
{
    // First element will be "set" or "s"
    // This methods serves to keep the main loop cleaner
    // go to GuessPriority() or GuessType() depending on the 2nd element, if it's invalid then print an error message with the user's mistake, add typo check if you wanna go the extra mile

}

void GuessPriority(string[] args)
{
    // live cmd
    // First element will be "set" or "s", 2nd element will be ("priority" or "p")
    // GOAL : use GameLoop.W_GuessPriority() to submit the desired priority to the back end
    // GOAL : save the desired priority to the local incidentdata
    // GOAL : limit guessing to once per incident

}

void GuessType(string[] args)
{
    // live cmd
    // First element will be "set" or "s", 2nd element will be ("type" or "t")
    // GOAL : use GameLoop.W_GuessIncidentType() to submit the desired type to the back end
    // GOAL : save the desired type to the local incidentdata
    // GOAL : limit guessing to once per incident

}

void IntroSettings(string[] args)
{
    // intro cmd
    // First element will be "settings" or "s"
    // GOAL : print list of settings to the user if no argument is given
    // GOAL : let the user tweak the settings field (found on line 26)
    // GOAL : print confirmation after every change and validate them
    // RECOMMENDATION : use this input form for goal 2;
    //      1              2                3
    //  (settings) (name of setting) (desired value)

    if (args.Length == 1) //User only typed "settings" or "s"
    {
        Console.WriteLine("-----Current settings-----");
        Console.WriteLine($"TravelTimeConst: {travelTimeConst}");
        Console.WriteLine($"CompletionRestTime: {CompletionRestTime}");
        Console.WriteLine($"IncidentsThisShift: {IncidentsThisShift}");
        Console.WriteLine($"incidentStartTimeLowerBound: {incidentStartTimeLowerBound}");
        Console.WriteLine($"incidentStartTimeUpperBound: {incidentStartTimeUpperBound}");
        Console.WriteLine("Use this input if you want to change your settings:\n s <setting name> <new value>");
        Console.WriteLine("Example: s CompletionRestTime 15");
    }
    else if (args.Length == 3) //User typed <"s"> <SettingName> <Value>
    {
        ChangeIntroSettings(args[1], args[2]);
    }

    void ChangeIntroSettings(string settingName, string value)
    {
        switch (settingName)
        {
            case "traveltimeconst":
                if (double.TryParse(value, out double newTravel) && newTravel > 0)
                {
                    travelTimeConst = newTravel;
                    Console.WriteLine($"travelTimeConst set to {travelTimeConst}");
                }
                else
                {
                    Console.WriteLine("Invalid value: must be a number greater than 0");
                }
                break;

            case "completionresttime":
                if (double.TryParse(value, out double newRest) && newRest > 0)
                {
                    CompletionRestTime = newRest;
                    Console.WriteLine($"CompletionRestTime set to {CompletionRestTime}");
                }
                else
                {
                    Console.WriteLine("Invalid value: must be a number greater than 0");
                }
                break;

            case "incidentsthisshift":
                if (int.TryParse(value, out int newIncidents) && newIncidents > 0)
                {
                    IncidentsThisShift = newIncidents;
                }
                else
                {
                    Console.WriteLine("Invalid value: must be a whole number, greater than 0");
                }
                break;

            case "incidentstarttimelowerbound":
                if (int.TryParse(value, out int newLowerBound) && newLowerBound > 0 && incidentStartTimeUpperBound > newLowerBound)
                {
                    newLowerBound = incidentStartTimeLowerBound;
                }
                else
                {
                    Console.WriteLine("Invalid value: must be a whole number, greater than 0 and smaller than incidentStartTimeUpperBound");
                }
                break;
            
            case "incidentstarttimeupperbound":
                if (int.TryParse(value, out int newUpperBound) && newUpperBound > 0 && newUpperBound > incidentStartTimeLowerBound)
                {
                    newUpperBound = incidentStartTimeUpperBound;
                }
                else
                {
                    Console.WriteLine("Invalid value: must be a whole number, greater than 0 and greater than incidentStartTimeLowerBound");
                }
                break;

            default:
                InvalidCommand(mri);
                break;
        }
    }
}