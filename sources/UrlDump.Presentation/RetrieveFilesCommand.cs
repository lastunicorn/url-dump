using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.RequestR;
using DustInTheWind.UrlDump.Application.Retrieve;

namespace DustInTheWind.UrlDump.Presentation;

[AnonymousCommand]
public class RetrieveFilesCommand : IConsoleCommand
{
    private readonly RequestBus requestBus;

    [AnonymousParameter(Order = 1)]
    public string ConfigFileName { get; set; }

    public RetrieveFilesCommand(RequestBus requestBus)
    {
        this.requestBus = requestBus ?? throw new ArgumentNullException(nameof(requestBus));
    }

    public async Task Execute()
    {
        Console.WriteLine(ConfigFileName);

        RetrieveRequest request = new()
        {
            ConfigFileName = ConfigFileName
        };

        await requestBus.SendAsync(request);
    }
}