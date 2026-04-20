using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.UrlDump.Application.Retrieve;
using MediatR;

namespace DustInTheWind.UrlDump.Presentation;

[AnonymousCommand]
public class RetrieveFilesCommand : IConsoleCommand
{
    private readonly IMediator mediator;

    [AnonymousParameter(Order = 1)]
    public string ConfigFileName { get; set; }

    public RetrieveFilesCommand(IMediator mediator)
    {
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    public async Task Execute()
    {
        Console.WriteLine(ConfigFileName);

        RetrieveRequest request = new()
        {
            ConfigFileName = ConfigFileName
        };

        await mediator.Send(request);
    }
}