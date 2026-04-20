namespace DustInTheWind.UrlDump.Ports.LogAccess;

public interface ILog
{
    void Write(string text);

    void Write(Exception ex);

    void Dispose();
}