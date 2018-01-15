using System;

namespace UrlDump.RetrievingFiles
{
    internal class DownloadFileEventHandler : EventArgs
    {
        public string SourceUrl { get; }
        public string DestinationFilePath { get; }

        public DownloadFileEventHandler(string sourceUrl, string destinationFilePath)
        {
            SourceUrl = sourceUrl;
            DestinationFilePath = destinationFilePath;
        }
    }
}