namespace DustInTheWind.UrlDump.Domain;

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