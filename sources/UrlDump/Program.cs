using System;
using DustInTheWind.ConsoleTools;

namespace UrlDump
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("UrlDump");
                Console.WriteLine();

                Action action = new Action();
                action.Execute();

                Console.WriteLine();
                Console.WriteLine("Done!");
            }
            catch (Exception ex)
            {
                CustomConsole.WriteError(ex);
            }
            finally
            {
                Pause.QuickPause();
            }
        }
    }
}