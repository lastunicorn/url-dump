using DustInTheWind.UrlDump.Ports.LogAccess;

namespace DustInTheWind.UrlDump.Adapters.LogAccess;

public class Log : IDisposable, ILog
{
    private readonly StreamWriter streamWriter;

    public Log()
    {
        string logFileName = string.Format("log - {0:yyyy MM dd HHmmss}.log", DateTime.Now);
        streamWriter = new StreamWriter(logFileName);
    }

    public void Write(string text)
    {
        streamWriter.WriteLine("[{0:yyyy-MM-dd HH:mm:ss.fff}] {1}", DateTime.Now, text);
        streamWriter.Flush();
    }

    public void Write(Exception ex)
    {
        streamWriter.WriteLine("[{0:yyyy-MM-dd HH:mm:ss.fff}] {1}", DateTime.Now, ex);
        streamWriter.Flush();
    }

    public void Dispose()
    {
        if (streamWriter != null)
        {
            streamWriter.Flush();
            streamWriter.Dispose();
        }
    }
}