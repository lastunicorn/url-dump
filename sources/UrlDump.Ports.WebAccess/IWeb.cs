namespace DustInTheWind.UrlDump.Ports.WebAccess;

public interface IWeb
{
    Task GetFile(string url, string destinationFilePath);
}