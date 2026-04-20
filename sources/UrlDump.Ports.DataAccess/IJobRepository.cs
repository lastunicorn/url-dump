using DustInTheWind.UrlDump.Domain;

namespace DustInTheWind.UrlDump.Ports.DataAccess;

public interface IJobRepository
{
    IEnumerable<JobTemplate> GetAll(string location);
}