using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;

namespace UrlDump.RetrievingFiles
{
    internal class Dumper : IDisposable
    {
        private readonly TaskInfo taskInfo;
        private readonly WebClient webClient;
        private bool disposed;

        public EventHandler<DownloadingFileEventHandler> DownloadingFile;

        private void OnDownloadingFile(DownloadingFileEventHandler e)
        {
            DownloadingFile?.Invoke(this, e);
        }

        public Dumper(TaskInfo taskInfo)
        {
            if (taskInfo == null) throw new ArgumentNullException(nameof(taskInfo));

            this.taskInfo = taskInfo;

            webClient = new WebClient();
        }

        public void Run()
        {
            if (!Directory.Exists(taskInfo.DestinationDirectory))
                Directory.CreateDirectory(taskInfo.DestinationDirectory);

            List<int> indexes = Enumerable.Range(taskInfo.StartIndex, taskInfo.EndIndex - taskInfo.StartIndex + 1)
                .ToList();

            indexes.Shuffle();

            Random random = new Random();
            
            foreach (int i in indexes)
            {
                Thread.Sleep(random.Next(10000, 20000));

                string url = CreateUrl(i);
                string destinationFilePath = GetDestinationFilePath(url);

                var eventArgs = new DownloadingFileEventHandler(url, destinationFilePath);
                OnDownloadingFile(eventArgs);

                webClient.DownloadFile(url, destinationFilePath);
            }
        }

        private string GetDestinationFilePath(string url)
        {
            string fileName = Path.GetFileName(url);
            return Path.Combine(taskInfo.DestinationDirectory, fileName);
        }

        private string CreateUrl(int i)
        {
            return string.Format(taskInfo.UrlTemplate, i);
        }

        public void Dispose()
        {
            if (disposed)
                return;

            webClient.Dispose();

            disposed = true;
        }
    }
}
