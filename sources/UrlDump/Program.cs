using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.UrlDump.Presentation;

namespace DustInTheWind.UrlDump;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        try
        {
            ConsoleTools.Commando.Application application = ApplicationBuilder.Create()
                .ConfigureServices(DependenciesSetup.ConfigureContainer)
                .RegisterCommandsFrom(typeof(RetrieveFilesCommand).Assembly)
                .HandleExceptions(HandleApplicationException)
                .Build();

            application.Ended += HandleApplicationEnded;
            application.Starting += HandleApplicationStarting;

            await application.RunAsync(args);

        }
        catch (Exception ex)
        {
            CustomConsole.WriteError(ex);
        }
    }

    private static void HandleApplicationStarting(object sender, EventArgs e)
    {
        ApplicationHeader applicationHeader = new();
        applicationHeader.Display();
    }

    private static void HandleApplicationEnded(object sender, EventArgs e)
    {
        CustomConsole.WriteLine();
        CustomConsole.WriteLineSuccess("All Done!");
    }

    private static void HandleApplicationException(object sender, UnhandledApplicationExceptionEventArgs e)
    {
        CustomConsole.WriteError(e.Exception);
    }
}