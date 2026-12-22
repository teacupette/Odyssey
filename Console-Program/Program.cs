using Project.Core;
using static System.Math;
using static System.Random;

//*****************  LOOKUP TABLES  ***********************
Dictionary<string, IncidentType> IncidentType_LOOKUP = new Dictionary<string, IncidentType>
{
    ["medical"] = IncidentType.Medical,
    ["m"] = IncidentType.Medical,
    ["fire"] = IncidentType.Fire,
    ["f"] = IncidentType.Fire,
    ["police"] = IncidentType.Police,
    ["p"] = IncidentType.Police
};
Dictionary<string, IncidentPriority> IncidentPriority_LOOKUP = new Dictionary<string, IncidentPriority>
{
    ["low"] = IncidentPriority.Low,
    ["l"] = IncidentPriority.Low,
    ["medium"] = IncidentPriority.Medium,
    ["m"] = IncidentPriority.Medium,
    ["high"] = IncidentPriority.High,
    ["h"] = IncidentPriority.High
};
//***************  END LOOKUP TABLES  *********************


// **************** SETTINGS FIELD ***********************
double travelTimeConst = 2.5; //How long units take to travel a certain distance
double CompletionRestTime = 10;
int IncidentsThisShift = 5;
double incidentStartTimeLowerBound = 10; //Min. time for an incident to take place
double incidentStartTimeUpperBound = 40; //Max. time for an incident to take place
// ************** END SETTINGS FIELD *********************


bool ingame = false;
string[] FI;
DataEmergencyUnit[] emergencyUnits = [];
DataStation[] stations = [];
DataIncident[] incidents = [];

//intro text
Console.WriteLine("---------Dispatcher Simulator---------\n\nIn this interface you can mainly start the game, \nchange settings and get an overview of the available commands\nWrite \"help\" for a list of all the commands");



void FEMC(string InputLine = "T:\\> ")
{
    Console.Write("\n" + InputLine);
    string? input = Console.ReadLine();
    if (ingame) { GameLoop.UpdateGame(); GetIncidents(); emergencyUnits = GameLoop.GetEmergencyUnits(); }
    if (input == null)
    {
        InvalidCommand();
        return;
    }
    else
    {
        FI = input.ToLower().TrimEnd().Split(' ');
    }

    if (FI[0] == "quit") { Environment.Exit(0); }
    if (FI[0] == "clear" || FI[0] == "c") { Console.Clear(); return; }
    if (ingame)
    {
        switch (FI[0])
        {
            case "help":
                GameHelp(FI);
                return;

            case "list":
            case "l":
                ListType(FI);
                return;

            case "view":
            case "v":
                ViewIncident(FI);
                return;

            case "set":
            case "s":
                GuessHandler(FI);
                return;

            case "assign":
            case "a":
                AssignUnit(FI);
                return;

            case "report":
            case "r":
                TryReport();
                return;
        }
    }
    else
    {
        switch (FI[0])
        {
            case "start":
                IntroStartGame();
                return;

            case "help":
                IntroHelp(FI);
                return;

            case "settings":
            case "s":
                IntroSettings(FI);
                return;
        }
    }
    InvalidCommand(FI);
}



void MainLoop()
{
    if (ingame) { GameLoop.UpdateGame(); }
    FEMC();
}
while (true)
{
    MainLoop();
}

void GetIncidents()
{
    DataIncident[] t_ActiveIncidents = GameLoop.GetActiveIncidents();
    for (int i = 0; i < t_ActiveIncidents.Length; i++)
    {
        if (Equals(t_ActiveIncidents[i], incidents[i]))
        {
            continue;
        }
        if (incidents[i] == null)
        {
            incidents[i] = t_ActiveIncidents[i];
        }
        if (incidents[i].status != t_ActiveIncidents[i].status)
        {
            incidents[i].status = t_ActiveIncidents[i].status;
        }

    }


    // incidents will be periodically made accessible
    // GOAL : assure that new incidents are loaded to incidents[]
    // GOAL : assure that already saved data is not overwritten

}

void InvalidCommand(string[]? args = null)
{
    // this method is ran when the input fits no category
    // GOAL : Print that the user has given an invalid cmd, maybe typo check

    // TEMPORARY NEXT LINE :
    Console.WriteLine("INVALID COMMAND GENERIC");

}

void IntroHelp(string[] args)
{
    if (args.Length == 1)
    {
        Console.WriteLine("start - starts the programm");
        Console.WriteLine("help - displays a list of commands, or the specifics of a command");
        Console.WriteLine("setting (s) - shows changeable settings, or lets one change the settings");
        Console.WriteLine("quit - stops the programm");
        Console.WriteLine("clear (c) - clears the terminal");
    }
    else
    {
        switch (args[1])
        {
            case "start":
                Console.WriteLine("Start command");
                Console.WriteLine("start");
                Console.WriteLine("Starts the programm");
                break;

            case "help":
                Console.WriteLine("Help command");
                Console.WriteLine("help <command>");
                Console.WriteLine("Displays a detailed description of the specified command");
                break;

            case "settings":
            case "s":
                Console.WriteLine("Settings command");
                Console.WriteLine("<s/settings> <SettingName> <Value>");
                Console.WriteLine("Change a specific setting to a specifc value");
                break;

            case "quit":
                Console.WriteLine("Quit command");
                Console.WriteLine("quit");
                Console.WriteLine("Stops the programm");

                break;

            default:
                Console.WriteLine("Invalid parameter for help");
                InvalidCommand();
                break;
        }
    }

    // intro cmd
    // First element will be "help"
    // GOAL : Print short manual on how to use all Intro commands (start, help, settings, quit, clear)
    // GOAL : Print detailed instructions on a certain intro command if specified
    // GOAL : Note that GameHelp handles actual functionality in the game loop and is ran when running "help" when the game is active

}

void GameHelp(string[] args)
{
    if (args.Length == 1)
    {
        Console.WriteLine("list (l) - lists incidents, stations or emergencyunits with their properties");
        Console.WriteLine("view (v) + id - displays information about the incident that has that id");
        Console.WriteLine("set (s) - sets the priority or type of an incident");
        Console.WriteLine("assign (a) - assigns a unit to an incident");
        //Console.WriteLine("start - starts the game"); ???
        Console.WriteLine("report (r) - if you've submitted everything needed for ongoing incidents, stops the game and gives you a report on how you did"); //needs to be changed

        Console.WriteLine("clear (c) - clears the terminal");
        Console.WriteLine("help - displays a list of commands, or the specifics of a command: e.g. \"help set\"");
        Console.WriteLine("quit - quits the app");
    }
    else
    {
        switch (args[1]) //missing view (v) and report (r)
        {

            case "list":
            case "l":
                Console.WriteLine("List command");
                Console.WriteLine("list <Item>");
                Console.WriteLine("Lists the types and properties of the item");
                Console.WriteLine("Possible items are units, incident or station");
                Console.WriteLine("Alias : l");
                break;

            case "view":
            case "v":
                Console.WriteLine("View Command");
                Console.WriteLine("view");
                Console.WriteLine("On its own, the command will show you a list of all current incidents");
                Console.WriteLine("view <incident name/ID>");
                Console.WriteLine("This command will show you the call and specific details about the specified incident");
                Console.WriteLine("Alias : v");
                break;
            // Same thing as the report section, im unsure if i fully understand the code, so pls check, thank u in advance :)
            case "set":
            case "s":
                Console.WriteLine("Set command");
                Console.WriteLine("set priority <incident ID> <priority level>");
                Console.WriteLine("Sets the priority of an incident to a specified level");
                Console.WriteLine("Possible priorities are low (l), medium (m) and high (h)");
                Console.WriteLine("set type <incident ID> <type>");
                Console.WriteLine("Sets the type of an incident");
                Console.WriteLine("Possible types are medical (m), police (p) and fire (f)");
                Console.WriteLine("Alias : s");
                break;

            case "assign":
            case "a":
                Console.WriteLine("Assign command");
                Console.WriteLine("assign <unit id / name> <incident id / name>");
                Console.WriteLine("Assign a unit with a specified ID or Name to an incident of specified ID");
                Console.WriteLine("Alias : a");
                break;

            case "start":
                Console.WriteLine("Start command");
                Console.WriteLine("start");
                Console.WriteLine("Starts the game");
                break;

            case "report":
            case "r":
                Console.WriteLine("Report command");
                Console.WriteLine("report");
                Console.WriteLine("Makes a report of your shift if you've assigned everything needed to all ongoing incidents");
                Console.WriteLine("Alias : r");
                break;
            // Pls check this over, i still am sick so i might have missed smtn ^^'

            case "clear":
            case "c":
                Console.WriteLine("Clear the console");
                Console.WriteLine("clear");
                Console.WriteLine("Alias : c");
                break;

            case "help":
                Console.WriteLine("Help Command");
                Console.WriteLine("help <command>");
                Console.WriteLine("Displays a detailed description of the specified command: e.g. \"help set\"");
                break;

            default:
                Console.WriteLine("Invalid parameter for help");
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
    if (args.Length == 1) //User typed "list" or "l"
    {
        Console.WriteLine("----------Available lists----------");
        Console.WriteLine("Emergency units:\tunits (u)");
        Console.WriteLine("Emergency stations:\tstations (s)");
        Console.WriteLine("Incidents:\t\tincidents (i)");
        Console.WriteLine("\nInput: l <list type>");
        Console.WriteLine("Example: l units\n");
    }
    else if (args.Length == 2)//User typed <"l"> <list type>
    {
        int t_index = 0;
        switch (args[1])
        {

            case "units":
            case "u":
                Console.WriteLine("---------------------Emergency units---------------------");
                Console.WriteLine("| {0,-20} | {1,-5} | {2,-30} | {3, -15} |", "Units", "ID", "Type", "Status");
                foreach (DataEmergencyUnit obj in emergencyUnits)
                {
                    string ListUnits = String.Format("| {0,-20} | {1,-5} | {2,-30} | {3,-15} |", obj?.name, t_index, obj?.emergencyUnitType, obj?.status);
                    Console.WriteLine(ListUnits);
                    t_index++;
                }
                break;

            case "stations":
            case "s":
                Console.WriteLine("------------Stations------------");
                Console.WriteLine("| {0,-20} | {1,-5} |", "Station", "ID");

                foreach (DataStation obj in stations)
                {
                    string ListUnits = String.Format("| {0,-20} | {1,-5} |", obj?.name, t_index);
                    Console.WriteLine(ListUnits);
                    t_index++;
                }
                break;

            case "incidents":
            case "i":
                Console.WriteLine("----------------------------------------------Incidents----------------------------------------------");
                Console.WriteLine("| {0,-50} | {1,-5} | {2,-20} | {3,-20} | {4,-20} |", "Name", "ID", "Status", "Priority", "Type");

                foreach (DataIncident obj in incidents)
                {
                    if (obj == null) { continue; }
                    string ListIncidents = string.Format("| {0,-50} | {1,-5} | {2,-20} | {3,-20} | {4,-20} |", obj?.name, t_index, obj?.status, obj?.priorityGuess, obj?.typeGuess);
                    t_index++;
                    Console.WriteLine(ListIncidents);
                }
                Console.WriteLine("For more details, use the view input: v <Name> or v <ID>");
                break;

            default:
                Console.WriteLine("Incorrect list name");
                break;
        }
    }
    // live cmd
    // First element will be "list" or "l"
    // the correct aliases for the types are : (emergencyunits, units, u) or (stations, s) or (incidents, i)
    // GOAL : Print list of all desired properties (IDs and Names ARE A MUST) of the desired type 
    // (try to make them uniform length so it makes a nice table)
}

void IntroStartGame()
{
    // intro cmd

    // ingame = true; is provisional for debugging but it will be contained
    // GOAL : run GameLoop.Init() with the desired settings and then go to the game loop on the front end aswell.

    GameLoop.Init
    (
        travelTimeConst,
        CompletionRestTime,
        IncidentsThisShift,
        incidentStartTimeLowerBound,
        incidentStartTimeUpperBound
    );
    emergencyUnits = GameLoop.GetEmergencyUnits();
    stations = GameLoop.GetStations();
    incidents = new DataIncident[IncidentsThisShift];
    ingame = true;
    Console.Clear();
    Console.WriteLine("Simulator is live!");
    Console.WriteLine("\nWith the help command you can again see all the available commands\n\nHow it works:\nAll the different commands are used to list incidents or assign units to incidents, etc.\nFirst you would list your incidents and view the call, then set the priority and type, and lastly assign a unit\nWhen you have worked trough all incidents, you can submit your report and see how well you did\n\nGood luck!");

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

    if (args.Length != 3)
    {
        Console.WriteLine("Parameters not given/missing!");
        Console.WriteLine("Usage: assign <unit id / name> <incident id / name>");
        return;
    }


    //getting unit index
    int unitIndex = -1;
    if (int.TryParse(args[1], out int unitId))
    {
        if (unitId >= 0 && unitId < emergencyUnits.Length)
        {
            unitIndex = unitId;
        }
    }
    else
    {
        for (int i = 0; i < emergencyUnits.Length; i++)
        {
            if (emergencyUnits[i].name == args[1])
            {
                unitIndex = i;
                break;
            }
        }
    }

    if (unitIndex < 0)
    {
        Console.WriteLine($"Unit with ID or name \"{args[1]}\" does not exist");
        return;
    }

    DataEmergencyUnit selectedUnit = emergencyUnits[unitIndex];
    if (selectedUnit.status != AvailabilityStatus.Available)
    {
        Console.WriteLine($"Unit \"{selectedUnit.name}\" is unavailable");
        return;
    }
    else
    {
        emergencyUnits[unitIndex].SetStatus(AvailabilityStatus.Unavailable);
    }


    //getting incident index
    int incidentIndex = -1;
    if (int.TryParse(args[2], out int incidentId))
    {
        if (incidentId >= 0 && incidentId < incidents.Length && incidents[incidentId] != null)
        {
            incidentIndex = incidentId;
        }
    }
    /* Broken because of spaces in incident names
    else
    {
        for (int i = 0; i < incidents.Length; i++)
        {
            if (incidents[i] != null && incidents[i].name == args[2])
            {
                incidentIndex = i;
                break;
            }
        }
    }*/

    if (incidentIndex < 0)
    {
        Console.WriteLine($"Incident with ID or name \"{args[2]}\" does not exist");
        return;
    }

    //Trying to asign unit to incident
    DataIncident selectedIncident = incidents[incidentIndex];
    if (!GameLoop.W_SendEmergencyUnit(unitIndex, incidentIndex))
    {
        Console.WriteLine("The unit could not be assigned to the incident");
        return;
    }

    selectedUnit.SetStatus(AvailabilityStatus.Unavailable);



    int routeLength = Math.Abs(selectedUnit.position[0] - selectedIncident.position[0]) + Math.Abs(selectedUnit.position[1] - selectedIncident.position[1]);
    double travelTime = CompletionRestTime + travelTimeConst * routeLength;

    Console.WriteLine($"Assigned {selectedUnit.name} to {selectedIncident.name}");
    Console.WriteLine($"Estimated travel and completion time: {travelTime:F1} seconds");
}

void GuessHandler(string[] args)
{
    // First element will be "set" or "s"
    // This methods serves to keep the main loop cleaner
    // 2nd element will be incident ID
    // go to GuessPriority() or GuessType() depending on the 3rd element, if it's invalid then print an error message with the user's mistake, add typo check if you wanna go the extra mile

    if (args.Length < 3)
    {
        Console.WriteLine("Parameters not given/missing!");
    }
    else
    {
        if (args[1] == "priority" || args[1] == "p")
        {
            GuessPriority(args);
        }
        else if (args[1] == "type" || args[1] == "t")
        {
            GuessType(args);
        }
        else
        {
            Console.WriteLine("Parameter not recognized! Check for possible typos or invalid parameters");
        }
    }
}
void TryReport()
{
    // live cmd
    // Command r
    // use GameLoop.GetReport(); to get a report when the game is finished, note that the method will return null if you haven't submitted everything necessary
    // GOAL : if it returns null -> inform the player
    // GOAL : if it returns an actual DataReport object then end the game and display the data
    DataReport? Report = GameLoop.GetReport();
    int RightTypes = 0;
    int RightUnits = 0;
    int RightPriorities = 0;
    if (Report == null)
    {
        Console.WriteLine("You have not submitted everything necessary to end your shift or there is nothing to report on!");
        return;
    }
    Console.WriteLine("Shift over!");
    Console.WriteLine("Score:" + Report.Score + "\n");
    for (int i = 0; i < IncidentsThisShift; i++)
    {

        Console.WriteLine("For incident ID " + i);
        Console.WriteLine("The correct type was: " + Report.CorrectType[i].ToString() + " and your guess was: " + Report.GuessedType[i].ToString());
        Console.WriteLine("The correct units to send were: " + Report.CorrectUnitsSent[i].ToString() + " and you sent: " + Report.GuessedUnitsSent[i].ToString());
        Console.WriteLine("The correct priority was: " + Report.CorrectPriorities[i].ToString() + " and you assigned it: " + Report.GuessedPriorities[i].ToString());
        if ((int)Report.CorrectType[i] == (int)Report.GuessedType[i])
        {
            RightTypes += 1;
        }
        if (Report.CorrectUnitsSent[i].ToString() == Report.GuessedUnitsSent[i].ToString())
        {
            RightUnits += 1;
        }
        if ((int)Report.CorrectPriorities[i] == (int)Report.GuessedPriorities[i])
        {
            RightPriorities += 1;
        }
    }
    Console.WriteLine("\nIn conclusion:");
    Console.WriteLine("You've correctly assigned " + RightTypes + " types of emergencies");
    Console.WriteLine("You've correctly sent " + RightUnits + "units to incidents");
    Console.WriteLine("And you've correctly assigned " + RightPriorities + "priorities of incidents");
    // Console.WriteLine("Correct Type Guesses:" + Report.CorrectType.ToString());
    // Console.WriteLine("Correct Units Sent:" + Report.CorrectUnitsSent.ToString());
    // Console.WriteLine("Correct Priorities Assigned:" + Report.CorrectPriorities.ToString());
    Console.WriteLine("The shift lasted from: " + Report.TimeStart + "to " + Report.TimeEnd);
    Console.WriteLine("Game over! Thank you for your service :)");
}
void GuessPriority(string[] args)
{
    // live cmd
    // First element will be "set" or "s", 2nd element will be Incident ID, 3rd element will be ("priority" or "p")
    // GOAL : use GameLoop.W_GuessPriority() to submit the desired priority to the back end (also allow 1 letter aliases for the priorities)
    // GOAL : save the desired priority to the local incidentdata


    if (args.Length < 4)
    {
        Console.WriteLine("Parameters not given/missing!");
        return;
    }

    try
    {
        int selectedIncidentId = Convert.ToInt32(args[2]);
        DataIncident selectedIncident = incidents[selectedIncidentId];

        if (!IncidentPriority_LOOKUP.ContainsKey(args[3]))
        {
            Console.WriteLine($"\"{args[3]}\" is not a valid Incident Priority");
            return;
        }


        GameLoop.W_GuessPriority(selectedIncidentId, IncidentPriority_LOOKUP[args[3]]);
        selectedIncident.priorityGuess = IncidentPriority_LOOKUP[args[3]];
    }

    catch
    {
        Console.WriteLine($"Incident with ID \"{args[2]}\" does not exist");
        return;
    }

}

void GuessType(string[] args)
{
    // live cmd
    // First element will be "set" or "s", 2nd element will be Incident ID, 3rd element will be ("type" or "t")
    // GOAL : use GameLoop.W_GuessIncidentType() to submit the desired type to the back end (also allow 1 letter aliases for the types)
    // GOAL : save the desired type to the local incidentdata
    if (args.Length < 4)
    {
        Console.WriteLine("Parameters not given/missing!");
        return;
    }

    try
    {
        int selectedIncidentId = Convert.ToInt32(args[2]);
        DataIncident selectedIncident = incidents[selectedIncidentId];

        if (!IncidentType_LOOKUP.ContainsKey(args[3]))
        {
            Console.WriteLine($"\"{args[3]}\" is not a valid Incident Type");
            return;
        }


        GameLoop.W_GuessIncidentType(selectedIncidentId, IncidentType_LOOKUP[args[3]]);
        selectedIncident.typeGuess = IncidentType_LOOKUP[args[3]];
    }

    catch
    {
        Console.WriteLine($"Incident with ID \"{args[2]}\" does not exist");
        return;
    }
}

void ViewIncident(string[] args)
{
    if (args.Length == 1)
    {
        ListType(new string[] { "list", "incidents" }); //Moves to case "incidents" within ListType
    }
    else if (args.Length == 2)
    {
        int t_index = 0;
        foreach (DataIncident obj in incidents)
        {
            if (obj == null) { continue; }
            if (args[1] == obj.name || args[1] == t_index.ToString())
            {
                Console.WriteLine($"----------Description----------\n{obj?.description}");
                Console.WriteLine($"----------Call----------\n{obj?.call}");
            }
            t_index++;
        }
    }
    else
    {
        Console.WriteLine("Invalid incident name or ID");
        InvalidCommand();
    }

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
        InvalidCommand(FI);
    }
}