// UrlDump
// Copyright (C) 2014-2018 Dust in the Wind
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

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;

namespace DustInTheWind.UrlDump.RetrievingFiles
{
    internal class Dumper
    {
        public string UrlTemplate { get; set; }
        public string DestinationDirectory { get; set; }
        public int StartIndex { get; set; }
        public int EndIndex { get; set; }

        public int MinSleep { get; set; }
        public int MaxSleep { get; set; }

        public event EventHandler<StartSleepEventHandler> StartSleep;

        public event EventHandler<DownloadFileEventHandler> DownloadingFile;
        public event EventHandler<DownloadFileEventHandler> DownloadedFile;

        public void Run()
        {
            if (MinSleep < 0 || MaxSleep < 0 || MinSleep > MaxSleep)
                throw new ApplicationException("Invalid MinSleep and/or MaxSleep values.");

            if (!Directory.Exists(DestinationDirectory))
                Directory.CreateDirectory(DestinationDirectory);

            List<int> indexes = Enumerable.Range(StartIndex, EndIndex - StartIndex + 1)
                .ToList();

            indexes.Shuffle();

            Random random = new Random();

            using (WebClient webClient = new WebClient())
            {
                foreach (int i in indexes)
                {
                    string url = CreateUrl(i);
                    string destinationFilePath = GetDestinationFilePath(url);

                    if (File.Exists(destinationFilePath))
                        continue;

                    if (MinSleep > 0 || MaxSleep > 0)
                        Sleep(random);

                    DownloadFileEventHandler eventArgs = new DownloadFileEventHandler(url, destinationFilePath);
                    OnDownloadingFile(eventArgs);

                    webClient.DownloadFile(url, destinationFilePath);

                    OnDownloadedFile(eventArgs);
                }
            }
        }

        private void Sleep(Random random)
        {
            int millisecondsTimeout = random.Next(MinSleep, MaxSleep);

            OnStartSleep(new StartSleepEventHandler(millisecondsTimeout));

            Thread.Sleep(millisecondsTimeout);
        }

        private string GetDestinationFilePath(string url)
        {
            string fileName = Path.GetFileName(url);
            return Path.Combine(DestinationDirectory, fileName);
        }

        private string CreateUrl(int i)
        {
            return string.Format(UrlTemplate, i);
        }

        private void OnDownloadingFile(DownloadFileEventHandler e)
        {
            DownloadingFile?.Invoke(this, e);
        }

        protected virtual void OnDownloadedFile(DownloadFileEventHandler e)
        {
            DownloadedFile?.Invoke(this, e);
        }

        protected virtual void OnStartSleep(StartSleepEventHandler e)
        {
            StartSleep?.Invoke(this, e);
        }
    }
}
