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
double incidentStartTimeLowerBound = 10; //Min. time for an incident to take place
double incidentStartTimeUpperBound = 40; //Max. time for an incident to take place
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
        InvalidCommand();
        return;
    }
    else
    {
        input.ToLower();
        mri = input.Split(' ');
    }

    if (mri[0] == "quit") { Environment.Exit(0); }
    if (mri[0] == "clear" || mri[0] == "c") { Console.Clear(); return; }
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
    if (ingame) { GameLoop.UpdateGame(); }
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

void InvalidCommand(string[] args = null)
{
    // this method is ran when the input fits no category
    // GOAL : Print that the user has given an invalid cmd, maybe typo check

    // TEMPORARY NEXT LINE :
    Console.WriteLine("INVALID COMMAND GENERIC");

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
    if(args.Length == 1)
    {
        Console.WriteLine("list (l) - lists incident types and their respective properties");
        Console.WriteLine("set (s) - sets the priority or type of an incident");
        Console.WriteLine("assign (a) - assigns a unit to an incident");
        Console.WriteLine("start - starts the game");
        Console.WriteLine("help - displays a list of commands, or the specifics of a command");
        Console.WriteLine("settings - displays the settings, or allows you to change the values of a setting");
    } else
    {
        switch(args[1]){

            case "list":
            case "l":
                 
                Console.WriteLine("List command");
                Console.WriteLine("list (Item)");
                Console.WriteLine("Lists the types and properties of the item");
                Console.WriteLine("Possible items are emergency unit, incident or station");
                break;

            case "set":
            case "s":

                Console.WriteLine("Set command");
                Console.WriteLine("set priority (priority level)");
                Console.WriteLine("Sets the priority of an incident to a specified level");
                Console.WriteLine("Possible priorities are "); //TODO WHEN WE KNOW THE ARGUMENTS
                Console.WriteLine("set type (type)");
                Console.WriteLine("Sets the type of an incident (Limited to one guess per incident!)");
                Console.WriteLine("Possible types are"); //TODO WHEN WE KNOW THE ARGUMENTS
                break;

            case "assign":
            case "a":

                Console.WriteLine("Assign command");
                Console.WriteLine("assign (unit ID/name) (Incident ID)");
                Console.WriteLine("Assign a unit with a specified ID or Name to an incident of specified ID");
                break;
            
            case "start":

                Console.WriteLine("Start command");
                Console.WriteLine("start");
                Console.WriteLine("Starts the game");
                break;

            case "help":

                Console.WriteLine("Help Command");
                Console.WriteLine("help (Command)");
                Console.WriteLine("Displays a detailed description of the specified command");
                break;

            case "settings":

                Console.WriteLine("Settings command");
                Console.WriteLine("settings");
                Console.WriteLine("Displays a list of the current settings");
                Console.WriteLine("settings (setting name) (value)");
                Console.WriteLine("Changes the value of a specific setting from the list");
                break;
            default:
                InvalidCommand();
                break;
        }   
    }
    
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
    if (args.Length == 1){
        Console.WriteLine("Parameter not given!");
    } else {
        if(args[1] == "priority")
        {
            GuessPriority(args);
        } else if(args[1] == "type")
        {
            GuessType(args);
        }
        else
        {
            Console.WriteLine("Parameter not recognized! Check for possible typos or invalid parameters");
        }
    }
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

void ViewIncident(string[] args)
{
    // live cmd
    // First element will be "view" or "v"
    // GOAL : If the 2nd element is an incident name or id, then show the call, description, etc. otherwise call out the error and use InvalidCommand()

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
        Console.WriteLine("----------Current settings----------");
        Console.WriteLine($"TravelTimeConst:\t\t{travelTimeConst}");
        Console.WriteLine($"CompletionRestTime:\t\t{CompletionRestTime}");
        Console.WriteLine($"IncidentsThisShift:\t\t{IncidentsThisShift}");
        Console.WriteLine($"incidentStartTimeLowerBound:\t{incidentStartTimeLowerBound}");
        Console.WriteLine($"incidentStartTimeUpperBound:\t{incidentStartTimeUpperBound}");
        Console.WriteLine("\nUse this input if you want to change your settings: s <setting name> <new value>");
        Console.WriteLine("Example: s CompletionRestTime 15\n");
    }
    else if (args.Length == 2) { Console.WriteLine("Missing value"); }
    else if (args.Length == 3) //User typed <"s"> <SettingName> <Value>
    {
        if (double.TryParse(args[2], out double newValue) && newValue > 0)
        {
            switch (args[1])
            {
                case "traveltimeconst":
                    travelTimeConst = newValue;
                    break;

                case "completionresttime":
                    CompletionRestTime = newValue;
                    break;

                case "incidentsthisshift":
                    IncidentsThisShift = (int)newValue;
                    break;

                case "incidentstarttimelowerbound":
                    if (newValue > incidentStartTimeUpperBound) { Console.WriteLine("min cannot be more than max"); break; }
                    incidentStartTimeLowerBound = newValue;
                    break;

                case "incidentstarttimeupperbound":
                    if (newValue < incidentStartTimeLowerBound) { Console.WriteLine("max cannot be smaller than min"); break; }
                    incidentStartTimeUpperBound = newValue;
                    break;

                default:
                    Console.WriteLine("Incorrect setting name (setting does not exist)");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid Value: must be a number greater than 0");
        }
    }
    else
    {
        InvalidCommand(mri);
    }
}