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