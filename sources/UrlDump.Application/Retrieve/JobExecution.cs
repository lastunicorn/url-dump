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

using DustInTheWind.UrlDump.Ports.DataAccess;

namespace DustInTheWind.UrlDump.Application.Retrieve;

internal class JobExecution
{
    private readonly Random random = new();

    private readonly Job job;
    private readonly List<int> urlIndexes;
    private int? index;

    public int SleepMilliseconds { get; private set; }

    public string SourceUrl { get; private set; }
    
    public string DestinationDirectory { get; private set; }

    public string DestinationFilePath { get; private set; }
    
    public JobExecution(Job job)
    {
        this.job = job ?? throw new ArgumentNullException(nameof(job));
        urlIndexes = job.EnumerateIndexes().ToList();
    }

    public bool MoveNext()
    {
        index ??= 0;

        if (index >= urlIndexes.Count)
            return false;

        index++;

        SleepMilliseconds = ComputeSleepMilliseconds();
        SourceUrl = CreateUrl();
        DestinationDirectory = job.DestinationDirectory;
        DestinationFilePath = GetDestinationFilePath(SourceUrl);

        return true;
    }

    private int ComputeSleepMilliseconds()
    {
        return job.AllowSleep
            ? random.Next(job.MinSleep, job.MaxSleep)
            : 0;
    }

    private string CreateUrl()
    {
        return string.Format(job.UrlTemplate, index);
    }

    private string GetDestinationFilePath(string url)
    {
        string fileName = Path.GetFileName(url);
        return Path.Combine(job.DestinationDirectory, fileName);
    }
}