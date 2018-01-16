using System;
using System.IO;

namespace DustInTheWind.UrlDump
{
    internal class LogFile : IDisposable
    {
        private readonly StreamWriter streamWriter;

        public LogFile()
        {
            string logFileName = string.Format("log - {0:yyyy MM dd HHmmss}.log", DateTime.Now);
            streamWriter = new StreamWriter(logFileName);
        }

        public void Write(string text)
        {
            streamWriter.WriteLine(string.Format("[{0:yyyy-MM-dd HH:mm:ss.fff}] {1}", DateTime.Now, text));
            streamWriter.Flush();
        }

        public void Write(Exception ex)
        {
            streamWriter.WriteLine(string.Format("[{0:yyyy-MM-dd HH:mm:ss.fff}] {1}", DateTime.Now, ex));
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
}
