namespace DustInTheWind.UrlDump.Ports.UserAccess
{
    public class DownloadedFileInfo
    {
        public string SourceUrl { get; init; }

        public string DestinationFilePath { get; init; }

        public Exception Exception { get; init; }
    }
}