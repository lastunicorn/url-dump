namespace DustInTheWind.UrlDump.Ports.WebAccess;

public interface IWeb
{
    void GetFile(string url, string destinationFilePath);
}