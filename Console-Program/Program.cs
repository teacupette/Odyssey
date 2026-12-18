using Project.Core;
//using Project.Data;
using static System.Math;
using static System.Random;

/*
D_IncidentCreator.MakeEmergencyUnitJson(
    [new EmergencyUnit(new DataEmergencyUnit(1,"Ambulance-FJ47",EmergencyUnitType.Ambulance, 1, AvailabilityStatus.Available, [1,1])),
    new EmergencyUnit(new DataEmergencyUnit(2,"Ambulance-CI90", EmergencyUnitType.Ambulance, 1, AvailabilityStatus.Available, [1,10])),
    new EmergencyUnit(new DataEmergencyUnit(3,"Firetruck-RX26", EmergencyUnitType.Firetruck, 1, AvailabilityStatus.Available, [100,12])),
    new EmergencyUnit(new DataEmergencyUnit(4,"Firetruck-BO87", EmergencyUnitType.Firetruck, 1, AvailabilityStatus.Available, [1,13])),
    new EmergencyUnit(new DataEmergencyUnit(5,"Firetruck-LP55", EmergencyUnitType.FiretruckLadder, 1, AvailabilityStatus.Available, [1,1])),
    new EmergencyUnit(new DataEmergencyUnit(6,"Firetruck-LJ31", EmergencyUnitType.FiretruckLadder, 1, AvailabilityStatus.Available, [1,1])),
    new EmergencyUnit(new DataEmergencyUnit(7,"Firetruck-TH05", EmergencyUnitType.FiretruckTraffic, 1, AvailabilityStatus.Available, [1,1])),
    new EmergencyUnit(new DataEmergencyUnit(8,"Firetruck-TK62", EmergencyUnitType.FiretruckTraffic, 1, AvailabilityStatus.Available, [1,1])),
    new EmergencyUnit(new DataEmergencyUnit(9,"Squadcar-YV54", EmergencyUnitType.PoliceCar, 1, AvailabilityStatus.Available, [1,1])),
    new EmergencyUnit(new DataEmergencyUnit(10,"Squadcar-GA77", EmergencyUnitType.PoliceCar, 1, AvailabilityStatus.Available, [1,1]))]
);



D_IncidentCreator.MakeIncidentJson(
    [new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.High, new DataIncident(1, "Fire at Perlegade", "Operator: \"112, what's your emergency?\"\nCaller: \"My shop's fire alarm has gone off. The address is Perlegade 67.\"\nOperator: \"What's your phone number, in case we get cut off?\"\nOperator: \"Are you at the shop now, or is anyone there?\"\nCaller: \"No, I'm at home, far away. I just got an alarm notification on my phone.\"\nOperator: \"Do you know of any smoke, fire, or smell, or has anyone nearby reported anything?\"\nCaller: \"No, I only know the alarm has been triggered.\"\nOperator: \"Is the building more than one floor, and is it connected to other buildings or homes?\"\nCaller: \"No, only ground floor, and it stands alone.\"\nOperator: \"What's the name of the shop, and your name?\"\nCaller: \"Alberts Bageri. Albert Mikkelsen.\"\nOperator: \"Is there anything dangerous inside, like gas, ovens that might be on, or other hazards?\"\nCaller: \"There are gas ovens, but they should be off at night.\"\nOperator: \"Has this alarm gone off falsely before?\"\nCaller: \"No, definitely not.\"\nOperator: \"Can the fire service access the building, or does someone need to bring a key?\"\nCaller: \"There's a key box by the front door. I can also drive over.\"\nOperator: \"Please don't go inside if you arrive before us. Wait outside and stay reachable on this number. We are sending help now.\"", "", [1,1])),
     new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.Medium, new DataIncident(2, "Fire alarm at Rådhustorvet", "Operator: \"112, what's your emergency?\"\nCaller: \"The fire alarm at our restaurant is going off. We're at Rådhustorvet 12.\"\nOperator: \"What's your phone number, in case we get cut off?\"\nOperator: \"Are you at the restaurant now, or is anyone there?\"\nCaller: \"Yes, I'm actually inside right now — I came to check after getting the alert.\"\nOperator: \"Do you see or smell any smoke or fire?\"\nCaller: \"I don't see flames, but there's a faint burning smell near the kitchen.\"\nOperator: \"Is the building more than one floor, and is it connected to other buildings or homes?\"\nCaller: \"It's two floors, and it shares a wall with the bakery next door.\"\nOperator: \"What's the name of the restaurant, and your name?\"\nCaller: \"Havnekroen. Mette Jørgensen.\"\nOperator: \"Is there anything dangerous inside, like gas, ovens that might be on, or other hazards?\"\nCaller: \"There's a gas stove, and I'm not sure if it was switched off after closing.\"\nOperator: \"Has this alarm gone off falsely before?\"\nCaller: \"Yes, twice this year, but I can smell something this time, so I don't think it's false.\"\nOperator: \"Can the fire service access the building, or does someone need to bring a key?\"\nCaller: \"The front door is unlocked right now since I'm here.\"\nOperator: \"Please leave the building immediately and wait outside at a safe distance. Stay reachable on this number. We are sending help now.\"", "", [1,1])),
     new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.Medium, new DataIncident(3, "Fire alarm at Østergade","Operator: \"112, what's your emergency?\"\nCaller: \"I'm getting a fire alarm notification for my apartment building. The address is Østergade 34.\"\nOperator: \"What's your phone number, in case we get cut off?\"\nOperator: \"Are you at the building now, or is anyone there?\"\nCaller: \"No, I'm at work, about twenty minutes away.\"\nOperator: \"Do you know of any smoke, fire, or smell, or has anyone nearby reported anything?\"\nCaller: \"No, but a neighbor just texted me saying she can hear the alarm going off in the stairwell.\"\nOperator: \"Is the building more than one floor, and is it connected to other buildings or homes?\"\nCaller: \"It's five floors, twelve apartments, and it's attached to the building next door.\"\nOperator: \"What's the name of the building or management company, and your name?\"\nCaller: \"It's managed by Sønderbo Ejendomme. My name is Thomas Lindgren.\"\nOperator: \"Is there anything dangerous inside, like gas, ovens that might be on, or other hazards?\"\nCaller: \"There's gas heating in some of the units, but I'm not sure which ones.\"\nOperator: \"Has this alarm gone off falsely before?\"\nCaller: \"Yes, once last winter because of burnt toast in a neighbor's kitchen.\"\nOperator: \"Can the fire service access the building, or does someone need to bring a key?\"\nCaller: \"The main door code is 4471, and the caretaker lives on the ground floor if needed.\"\nOperator: \"Please stay where you are and keep this number reachable. We are sending help now. If you reach the building before us, do not go inside.\"", "", [1,1])),
     new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.High, new DataIncident(4, "Fire at Industrivej", "Operator: \"112, what's your emergency?\"\nCaller: \"The fire alarm at the warehouse I manage just went off. It's at Industrivej 9.\"\nOperator: \"What's your phone number, in case we get cut off?\"\nOperator: \"Are you at the warehouse now, or is anyone there?\"\nCaller: \"No, I'm about ten minutes away. I got the alert on my phone.\"\nOperator: \"Do you know of any smoke, fire, or smell, or has anyone nearby reported anything?\"\nCaller: \"No, nothing yet, but no one's there this late to check.\"\nOperator: \"Is the building more than one floor, and is it connected to other buildings or homes?\"\nCaller: \"It's a single-floor warehouse, standalone, no other buildings attached.\"\nOperator: \"What's the name of the company, and your name?\"\nCaller: \"Sønderjysk Lager A/S. My name is Peter Clausen.\"\nOperator: \"Is there anything dangerous inside, like gas, chemicals, or other hazards?\"\nCaller: \"Yes — we store cleaning chemicals and some pallets of aerosol cans in the back section.\"\nOperator: \"Has this alarm gone off falsely before?\"\nCaller: \"Yes, a few times because of dust from the forklifts, but I can't rule it out this time.\"\nOperator: \"Can the fire service access the building, or does someone need to bring a key?\"\nCaller: \"There's a keypad entry, code 9281, on the side door.\"\nOperator: \"Please do not enter the building when you arrive. Wait outside at a safe distance and stay reachable on this number. We are sending help now, and I'll let them know about the chemicals inside.\"", "", [1,1])),
     new Incident(IncidentType.Police, IncidentStatus.Active, IncidentPriority.High, new DataIncident( 5, "Break-in at Møllegade", "Operator: \"112, what's your emergency?\"\nCaller: \"Someone's breaking into the house next door right now, I can hear glass breaking.\"\nOperator: \"What's the address, and what's your phone number in case we get cut off?\"\nCaller: \"Møllegade 22. My number is—\" (gives number)\nOperator: \"Are you inside your own home right now?\"\nCaller: \"Yes, I'm locked inside, watching through the window.\"\nOperator: \"Can you see how many people, and do you see any weapons?\"\nCaller: \"Just one person as far as I can tell. I don't see a weapon, but I can't be sure.\"\nOperator: \"Do you know if anyone is inside that house right now?\"\nCaller: \"No, the family is away — I'm watering their plants this week, that's how I know they're not home.\"\nOperator: \"What's your name, and do you know the homeowners' names?\"\nCaller: \"My name is Karina Holm. The house belongs to the Petersen family.\"\nOperator: \"Stay inside, keep your doors locked, and don't go outside or approach them. Stay on the line with me if you can. We are sending officers now.\"\nCaller: \"Okay, they're still near the back door.\"\nOperator: \"Keep watching from a safe distance inside and tell me if anything changes — if they enter the house, if they leave, or if you see a vehicle.\"", "", [1,1])),
     new Incident(IncidentType.Medical, IncidentStatus.Active, IncidentPriority.High, new DataIncident(6, "Medical Emergency at Nørregade", "Operator: \"112, what's your emergency?\"\nCaller: \"My husband is clutching his chest and says he can't breathe properly.\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"Nørregade 8, second floor. My number is—\" (gives number)\nOperator: \"Is he conscious and talking to you right now?\"\nCaller: \"Yes, but he's pale and sweating a lot, and he says the pain is going down his left arm.\"\nOperator: \"How old is he, and does he have any heart conditions or take any medication?\"\nCaller: \"He's 61. He has high blood pressure and takes medication for it, but no heart problems before.\"\nOperator: \"Is he able to sit or lie down comfortably?\"\nCaller: \"He's sitting on the couch right now.\"\nOperator: \"What's his name, and your name?\"\nCaller: \"His name is Jørgen Nielsen. I'm his wife, Birthe.\"\nOperator: \"Help him sit in a comfortable position, loosen any tight clothing, and don't let him walk around. If he has aspirin and isn't allergic, you can give him one to chew. Stay with him and call out if he loses consciousness or stops breathing. An ambulance is on the way.\"", "", [1,1])),
     new Incident(IncidentType.Medical, IncidentStatus.Active, IncidentPriority.High, new DataIncident(7, "Fall at Skovvej","Operator: \"112, what's your emergency?\"\nCaller: \"My daughter fell off her bike and hit her head, she's bleeding a lot.\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"We're on the bike path by Skovvej, near the playground. My number is—\" (gives number)\nOperator: \"Is she conscious and responding to you?\"\nCaller: \"Yes, she's crying and talking, but there's a lot of blood from her forehead.\"\nOperator: \"How old is she, and is she moving all her arms and legs normally?\"\nCaller: \"She's 8. Yes, she's moving everything, just really shaken up.\"\nOperator: \"Is she wearing a helmet?\"\nCaller: \"Yes, she had it on, it's cracked on one side.\"\nOperator: \"What's her name, and your name?\"\nCaller: \"Her name is Freja. I'm her father, Mads Sørensen.\"\nOperator: \"Keep her still and don't remove the helmet. Apply firm pressure to the cut with a clean cloth or your hand to control the bleeding. Keep talking to her and let me know if she becomes drowsy, confused, or vomits. An ambulance is on the way to the playground on Skovvej.\"", "", [1,1])),
     new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.High, new DataIncident( 8, "Car accident at Vestergade", "Operator: \"112, what's your emergency?\"\nCaller: \"There's been a car accident, two cars collided at the intersection of Vestergade and Jernbanegade.\"\nOperator: \"What's your phone number, in case we get cut off?\"\nOperator: \"Is anyone trapped inside either vehicle?\"\nCaller: \"I don't think so, both drivers are out, but one of them is limping and holding his leg.\"\nOperator: \"Are either of them bleeding heavily or unconscious?\"\nCaller: \"No bleeding that I can see, but the other driver looks shaken and is sitting on the curb.\"\nOperator: \"Is traffic still moving through the intersection?\"\nCaller: \"Yes, cars are swerving around the wreckage, it's dangerous.\"\nOperator: \"What's your name?\"\nCaller: \"Simon Vestergaard, I was driving behind them when it happened.\"\nOperator: \"If it's safe to do so, try to warn oncoming traffic or put on hazard lights, but don't put yourself at risk. Stay with the injured driver and keep him from walking around. An ambulance and police are on the way.\"", "", [1,1])),
     new Incident(IncidentType.Police, IncidentStatus.Active, IncidentPriority.High, new DataIncident( 9, "Noise complaint at Fjordvej", "Operator: \"112, what's your emergency?\"\nCaller: \"My neighbors are screaming at each other again, and I just heard something smash.\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"Fjordvej 15, apartment 3B. My number is—\" (gives number)\nOperator: \"Can you tell if anyone is being physically hurt?\"\nCaller: \"I heard a woman shout 'stop it' and then crying, I'm not sure if anyone's been hit.\"\nOperator: \"Have you seen this happen before?\"\nCaller: \"Yes, a few times, but I've never called before.\"\nOperator: \"What's your name?\"\nCaller: \"Lene Andersen, I live across the hall.\"\nOperator: \"Please stay in your own apartment and don't go over there. Keep your door locked. We are sending officers now.\"", "", [1,1])),
     new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.High, new DataIncident(10, "Kitchen fire at Skolegade", "Operator: \"112, what's your emergency?\"\nCaller: \"There's a fire in my kitchen, the curtains caught from the stove!\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"Skolegade 41, second floor. My number is—\" (gives number)\nOperator: \"Is everyone out of the apartment?\"\nCaller: \"My kids are with me in the hallway now, but the fire is spreading to the cabinets.\"\nOperator: \"How many people live there, and is everyone accounted for?\"\nCaller: \"Just me and my two kids, we're all out.\"\nOperator: \"What's your name?\"\nCaller: \"Camilla Sørensen.\"\nOperator: \"Leave the building immediately and close the door behind you if you can do so safely. Do not go back inside for anything. Wait outside at a safe distance. Fire service is on the way.\"", "", [1,1])),
     new Incident(IncidentType.Police, IncidentStatus.Active, IncidentPriority.High, new DataIncident(11, "Missing child near Kongensgade", "Operator: \"112, what's your emergency?\"\nCaller: \"I can't find my son, he was playing in the park and now he's gone.\"\nOperator: \"What's the park's address, and your phone number in case we get cut off?\"\nCaller: \"Byparken near Kongensgade. My number is—\" (gives number)\nOperator: \"How old is he, and what was he wearing?\"\nCaller: \"He's 5, wearing a blue jacket and red shoes.\"\nOperator: \"How long has he been missing?\"\nCaller: \"About ten minutes, I've looked everywhere nearby.\"\nOperator: \"What's his name, and your name?\"\nCaller: \"His name is Victor. I'm his mother, Pernille Dahl.\"\nOperator: \"Stay at the park so he can find his way back to you, and keep calling his name. Ask anyone nearby if they've seen him. We are sending officers now to help search.\"", "", [1,1])),
     new Incident(IncidentType.Medical, IncidentStatus.Active, IncidentPriority.High, new DataIncident(12, "Drowning man at Toldbodgade Harbor", "Operator: \"112, what's your emergency?\"\nCaller: \"Someone pulled a man out of the harbor, he's not breathing!\"\nOperator: \"What's the exact location, and your phone number in case we get cut off?\"\nCaller: \"The harbor by Toldbodgade, near the fishing boats. My number is—\" (gives number)\nOperator: \"Is he completely unresponsive? Do you know CPR?\"\nCaller: \"He's not moving or coughing. I've done a CPR course before, yes.\"\nOperator: \"I need you to start CPR right now — 30 chest compressions, then two breaths, and keep repeating. Can you do that?\"\nCaller: \"Yes, starting now.\"\nOperator: \"What's your name?\"\nCaller: \"Anders Krogh.\"\nOperator: \"Keep going, don't stop until paramedics arrive or he starts breathing on his own. I'll stay on the line with you.\"", "", [1,1])),
     new Incident(IncidentType.Fire, IncidentStatus.Active, IncidentPriority.High, new DataIncident(13, "Possible gas leak at Grønnegade", "Operator: \"112, what's your emergency?\"\nCaller: \"I smell gas really strongly in my stairwell, I think there's a leak.\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"Grønnegade 19. My number is—\" (gives number)\nOperator: \"Are you currently inside the building?\"\nCaller: \"Yes, but I'm heading outside now.\"\nOperator: \"Do you know how many apartments or people are in the building?\"\nCaller: \"There are six apartments, I'm not sure how many people are home right now.\"\nOperator: \"What's your name?\"\nCaller: \"Henrik Poulsen.\"\nOperator: \"Get everyone out of the building if you can do so quickly and safely, and do not turn on any lights, switches, or use your phone once outside near the building. Don't light anything or use an elevator. Wait outside at a safe distance. We are sending the fire service now.\"", "", [1,1])),
     new Incident(IncidentType.Police, IncidentStatus.Active, IncidentPriority.High, new DataIncident(14, "Brawl at Algade","Operator: \"112, what's your emergency?\"\nCaller: \"A group of guys is beating someone up outside the bar on Algade.\"\nOperator: \"What's the exact location, and your phone number in case we get cut off?\"\nCaller: \"Right outside Café Strøm on Algade. My number is—\" (gives number)\nOperator: \"How many people are involved, and is the person on the ground still conscious?\"\nCaller: \"Three guys against one. He's on the ground, still moving but not getting up.\"\nOperator: \"Are there any weapons involved?\"\nCaller: \"I didn't see any, just fists and kicking.\"\nOperator: \"What's your name?\"\nCaller: \"Jonas Reimer, I'm watching from across the street.\"\nOperator: \"Stay back and don't intervene. Keep watching from a safe distance and tell me if they leave or if anything changes. We are sending police and an ambulance now.\"", "", [1,1])),
     new Incident(IncidentType.Medical, IncidentStatus.Active, IncidentPriority.High, new DataIncident(15, "Allergic reaction at Bistro Lindegade", "Operator: \"112, what's your emergency?\"\nCaller: \"My friend just ate something with peanuts and her face and throat are swelling up fast.\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"We're at a restaurant, Bistro Lindegade on Lindegade. My number is—\" (gives number)\nOperator: \"Is she having trouble breathing?\"\nCaller: \"Yes, her voice sounds strange and she's struggling a bit.\"\nOperator: \"Does she carry an EpiPen or any allergy medication?\"\nCaller: \"Yes! She has one in her bag, I'm grabbing it now.\"\nOperator: \"What's her name, and your name?\"\nCaller: \"Her name is Sofie. I'm Nanna.\"\nOperator: \"Use the EpiPen now — remove the cap, press firmly against her outer thigh, and hold for a few seconds. Then keep her calm and sitting upright. An ambulance is on the way.\"", "", [1,1])),
     new Incident(IncidentType.Medical, IncidentStatus.Active, IncidentPriority.High, new DataIncident(16, "Fall at Kirkevej", "Operator: \"112, what's your emergency?\"\nCaller: \"My mother fell down the stairs at her house and can't get up.\"\nOperator: \"What's the address, and your phone number in case we get cut off?\"\nCaller: \"Kirkevej 5. My number is—\" (gives number)\nOperator: \"Is she conscious and talking to you?\"\nCaller: \"Yes, she's awake but says her hip hurts a lot and she can't move her leg properly.\"\nOperator: \"How old is she, and does she have any health conditions?\"\nCaller: \"She's 84, she has osteoporosis and takes blood thinners.\"\nOperator: \"Is she bleeding anywhere?\"\nCaller: \"No visible bleeding, just a lot of pain in her hip.\"\nOperator: \"What's her name, and your name?\"\nCaller: \"Her name is Grethe Lauridsen. I'm her daughter, Inge.\"\nOperator: \"Don't try to move her or help her stand, as it could be a fracture. Keep her still, cover her with a blanket to keep her warm, and stay with her. An ambulance is on the way.\"", "", [1,1])),
     new Incident(IncidentType.Police, IncidentStatus.Active, IncidentPriority.Medium, new DataIncident(17, "Unattended bag at the Sønderborg train station", "Operator: \"112, what's your emergency?\"\nCaller: \"There's an unattended bag left outside the train station entrance, it's been sitting there for a while.\"\nOperator: \"What's the exact location, and your phone number in case we get cut off?\"\nCaller: \"The main entrance of Sønderborg train station. My number is—\" (gives number)\nOperator: \"Did you see anyone leave it there, or does it look suspicious in any way?\"\nCaller: \"No, I didn't see who left it, but it's been there at least twenty minutes and no one's claimed it.\"\nOperator: \"Is the area around it still busy with people?\"\nCaller: \"Yes, people are walking right past it.\"\nOperator: \"What's your name?\"\nCaller: \"Martin Bruhn, station staff member.\"\nOperator: \"Please keep people away from the bag if you can do so calmly, and don't touch or open it yourself. We are sending officers to assess it now.\"", "", [1,1]))
    ]
);

;

D_IncidentCreator.MakeStationJson(
[new Station(new DataStation(1,"Hospital", new List<int>{1,2}, StationType.Hospital, 2, [1,1])),
 new Station(new DataStation(2,"Fire Station", new List<int>{3,4,5,6,7,8}, StationType.FireStation, 6, [1,1])),
 new Station(new DataStation(3,"Police Station", new List<int>{9,10}, StationType.PoliceStation, 2, [1,1]))
]);
*/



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
string[] mri;
DataEmergencyUnit[] emergencyUnits = [];
DataStation[] stations = [];
DataIncident[] incidents = [];

void Termin(string InputLine = "T:\\> ")
{
    Console.Write("\n" + InputLine);
    string? input = Console.ReadLine().TrimEnd();
    if (ingame) { GameLoop.UpdateGame(); GetIncidents(); }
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
    // if (mri[0] == "u") { GameLoop.UpdateGame(); return; }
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

            case "view":
            case "v":
                ViewIncident(mri);
                break;

            case "set":
            case "s":
                GuessHandler(mri);
                break;

            case "assign":
            case "a":
                AssignUnit(mri);
                break;

            case "report":
            case "r":
                TryReport();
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
        if (incidents[i].statusGuess != t_ActiveIncidents[i].statusGuess)
        {
            incidents[i].statusGuess = t_ActiveIncidents[i].statusGuess;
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
        Console.WriteLine("list (l) - lists incident types and their respective properties");
        Console.WriteLine("view (v) + id - displays information about the incident that has that id");
        Console.WriteLine("set (s) - sets the priority or type of an incident");
        Console.WriteLine("assign (a) - assigns a unit to an incident");
        //Console.WriteLine("start - starts the game"); ???
        Console.WriteLine("report (r) - WIP"); //needs to be changed

        Console.WriteLine("clear (c) - clears the terminal");
        Console.WriteLine("help - displays a list of commands, or the specifics of a command");
        Console.WriteLine("quit - quits the app");
    }
    else
    {
        switch (args[1]) //missing view (v) and report (r)
        {

            case "list":
            case "l":
                Console.WriteLine("List command");
                Console.WriteLine("list (Item)");
                Console.WriteLine("Lists the types and properties of the item");
                Console.WriteLine("Possible items are emergency unit, incident or station");
                Console.WriteLine("Alias : l");
                break;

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

            case "clear":
            case "c":
                Console.WriteLine("Clear the console");
                Console.WriteLine("clear");
                Console.WriteLine("Alias : c");
                break;

            case "help":
                Console.WriteLine("Help Command");
                Console.WriteLine("help <command>");
                Console.WriteLine("Displays a detailed description of the specified command");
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
                Console.WriteLine("| {0,-20} | {1,-5} | {2,-30} | {3, -10}", "Units", "ID", "Type", "Status");
                foreach (DataEmergencyUnit obj in emergencyUnits)
                {
                    string ListUnits = String.Format("| {0,-20} | {1,-5} | {2,-30} | {3,-10} |", obj?.name, t_index, obj?.emergencyUnitType, obj?.status);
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
                    string ListIncidents = string.Format("| {0,-50} | {1,-5} | {2,-20} | {3,-20} | {4,-20} |", obj?.name, t_index, obj?.statusGuess, obj?.priorityGuess, obj?.typeGuess);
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

    GameLoop.Init();
    emergencyUnits = GameLoop.GetEmergencyUnits();
    stations = GameLoop.GetStations();
    incidents = new DataIncident[IncidentsThisShift];
    ingame = true;
    Console.Clear();
    Console.WriteLine("Simulator is live!");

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
    // use GameLoop.GetReport(); to get a report when the game is finished, note that the method will return null if you haven't submitted everything necessary
    // GOAL : if it returns null -> inform the player
    // GOAL : if it returns an actual DataReport object then end the game and display the data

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
        Console.WriteLine($"Incident with the ID: \"{args[2]}\" dose not exist");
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
        Console.WriteLine($"Incident with the ID: \"{args[2]}\" dose not exist");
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
        foreach (DataIncident obj in incidents)
        {
            if (obj == null) { continue; } //Temp., until the gameloop is fixed
            if (args[1] == obj.name || args[1] == obj.ID.ToString())
            {
                Console.WriteLine($"----------Description----------\n{obj?.description}");
                Console.WriteLine($"----------Call----------\n{obj?.call}");
            }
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
        InvalidCommand(mri);
    }
}