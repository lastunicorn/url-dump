using MediatR;

namespace DustInTheWind.UrlDump.Application.Retrieve;

public class RetrieveRequest : IRequest
{
    public string ConfigFileName { get; set; }
}