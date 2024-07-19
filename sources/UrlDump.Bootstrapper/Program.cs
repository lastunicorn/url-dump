// URL Dump
// Copyright (C) 2014-2024 Dust in the Wind
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.

using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Commando.Setup.Autofac;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.UrlDump.Presentation;

namespace DustInTheWind.UrlDump.Bootstrapper;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        try
        {
            ApplicationHeader applicationHeader = new();
            applicationHeader.Display();

            ConsoleTools.Commando.Application application = ApplicationBuilder.Create()
                .ConfigureServices(ServicesSetup.Run)
                .RegisterCommandsFrom(typeof(RetrieveFilesCommand).Assembly)
                .HandleExceptions(HandleApplicationException)
                .Build();

            await application.RunAsync(args);

            CustomConsole.WriteLine();
            CustomConsole.WriteLineSuccess("All Done!");
        }
        catch (Exception ex)
        {
            CustomConsole.WriteError(ex);
        }
    }

    private static void HandleApplicationException(object sender, UnhandledApplicationExceptionEventArgs e)
    {
        CustomConsole.WriteError(e.Exception);
    }
}