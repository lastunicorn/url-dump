using System;

namespace UrlDump.RetrievingFiles
{
    internal class DownloadingFileEventHandler : EventArgs
    {
        public string SourceUrl { get; }
        public string DestinationFilePath { get; }

        public DownloadingFileEventHandler(string sourceUrl, string destinationFilePath)
        {
            SourceUrl = sourceUrl;
            DestinationFilePath = destinationFilePath;
        }
    }
}