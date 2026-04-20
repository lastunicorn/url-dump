namespace DustInTheWind.UrlDump.Domain;

public class JobInstance
{
    public string SourceUrl { get; set; }

    public string DestinationFilePath { get; set; }

    public int SleepMilliseconds { get; set; }
}