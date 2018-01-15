using System;
using DustInTheWind.ConsoleTools;

namespace UrlDump
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("UrlDump");
            Console.WriteLine();

            Action action = new Action();
            action.Execute();

            Console.WriteLine();
            Console.WriteLine("Done!");

            Pause.QuickPause();
        }
    }
}