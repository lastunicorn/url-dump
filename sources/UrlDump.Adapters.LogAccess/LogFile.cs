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

using DustInTheWind.UrlDump.Ports.LogAccess;

namespace DustInTheWind.UrlDump.Adapters.LogAccess;

public class LogFile : IDisposable, ILogFile
{
    private readonly StreamWriter streamWriter;

    public LogFile()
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