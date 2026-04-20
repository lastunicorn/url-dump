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

namespace DustInTheWind.UrlDump.Ports.DataAccess;

public class JobTemplate
{
    public string UrlTemplate { get; set; }

    public string DestinationDirectory { get; set; }

    public int StartIndex { get; set; }

    public int EndIndex { get; set; }

    public int MinSleep { get; set; }

    public int MaxSleep { get; set; }

    public bool AllowSleep => MinSleep > 0 && MinSleep < MaxSleep;

    public IEnumerable<int> EnumerateIndexes()
    {
        return Enumerable.Range(StartIndex, EndIndex - StartIndex + 1);
    }

    public IEnumerable<JobInstance> GenerateInstances()
    {
        return Enumerable.Range(StartIndex, EndIndex - StartIndex + 1)
            .Select(x =>
            {
                string sourceUrl = string.Format(UrlTemplate, x);
                string fileName = Path.GetFileName(sourceUrl);
                string destinationFilePath = Path.Combine(DestinationDirectory, fileName);

                return new JobInstance
                {
                    SourceUrl = sourceUrl,
                    DestinationFilePath = destinationFilePath,
                    SleepMilliseconds = AllowSleep
                        ? Random.Shared.Next(MinSleep, MaxSleep)
                        : 0
                };
            });
    }
}