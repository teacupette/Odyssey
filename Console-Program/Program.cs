using Project.Core;
using static System.Math;
using static System.Random;
using Project.Data;
using System.Dynamic;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Security;
using System.Linq.Expressions;

/*
tests.EUTest(2);
tests.ITest(2);
tests.STest(2);
*/
string[] mri;
void GVI(string InputLine = "Unknown> ")
{
    Console.Write(InputLine);
    string? input = Console.ReadLine();
    if (input == null || input == "")
    {
        mri = ["InvalidInput"];
    }
    else
    {
        mri = input.Split(' ');
    }
    if (mri[0] == "quit") { Environment.Exit(88); }
}

/*
GVI();
foreach (string? e in mri) { Console.WriteLine(e); }
//Console.WriteLine(mri); */
void S_MainMenu()
{
    Console.WriteLine("Intro message");
    Console.WriteLine("use \"help\" to see what you can do");
    Console.WriteLine("cmds: start , help , settings, quit");
    GVI();
    switch (mri[0])
    {
        case "start":
            break;
        case "help":
            break;
        default:
            Console.WriteLine("Invalid Input");
            break;
    }
}
while (true)
{
    S_MainMenu();
}