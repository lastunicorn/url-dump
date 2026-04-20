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

using DustInTheWind.UrlDump.Domain;
using DustInTheWind.UrlDump.Ports.DataAccess;
using Newtonsoft.Json;

namespace DustInTheWind.UrlDump.Adapters.DataAccess;

public class JobRepository : IJobRepository
{
    public IEnumerable<JobTemplate> GetAll(string location)
    {
        string json = File.ReadAllText(location);
        JProject jProject = JsonConvert.DeserializeObject<JProject>(json);

        string baseDirectory = jProject.BaseDirectory;

        foreach (JJob job in jProject.Tasks)
        {
            string destinationDirectory;

            if (Path.IsPathRooted(job.DestinationDirectory))
                destinationDirectory = job.DestinationDirectory;
            else if (baseDirectory != null)
                destinationDirectory = Path.Combine(baseDirectory, job.DestinationDirectory);
            else
                destinationDirectory = job.DestinationDirectory;

            yield return new JobTemplate
            {
                UrlTemplate = job.UrlTemplate,
                StartIndex = job.StartIndex,
                EndIndex = job.EndIndex,
                DestinationDirectory = destinationDirectory,
                MinSleep = job.MinSleep,
                MaxSleep = job.MaxSleep
            };
        }
    }
}