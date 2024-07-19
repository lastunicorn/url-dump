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
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Spinners;
using DustInTheWind.ConsoleTools.Spinners.Templates;
using DustInTheWind.UrlDump.RetrievingFiles;

namespace DustInTheWind.UrlDump
{
    internal class Action
    {
        private readonly Spinner spinner = new Spinner(new StickTemplate());
        private readonly ProgressBar progressBar = new ProgressBar();
        private Task progressBarTask;
        private readonly LogFile logFile;

        public Action(IProjectRepository )
        {
            logFile = new LogFile();
        }

        public void Execute(string fileName)
        {
            try
            {
                DumperProvider dumperProvider = new DumperProvider
                {
                    FileName = fileName
                };

                IEnumerable<Dumper> dumpers = dumperProvider.GetDumpers();

                foreach (Dumper dumper in dumpers)
                {
                    dumper.StartSleep += HandleDumperStartSleep;
                    dumper.DownloadingFile += HandleDownloadingFile;
                    dumper.DownloadedFile += HandleDownloadedFile;

                    try
                    {
                        dumper.Run();
                    }
                    finally
                    {
                        dumper.DownloadingFile -= HandleDownloadingFile;
                        dumper.DownloadedFile -= HandleDownloadedFile;
                    }
                }
            }
            catch (Exception ex)
            {
                logFile.Write(ex);
                throw;
            }
        }

        private void HandleDumperStartSleep(object sender, StartSleepEventHandler e)
        {
            progressBarTask = Task.Run(() =>
            {
                int totalMilliseconds = e.Milliseconds;

                if (totalMilliseconds < 1000)
                    return;

                Stopwatch stopwatch = Stopwatch.StartNew();

                int cursorTop = Console.CursorTop;

                progressBar.LabelText = $"Waiting {totalMilliseconds,6}ms";
                progressBar.Display();

                while (stopwatch.ElapsedMilliseconds < e.Milliseconds)
                {
                    progressBar.Value = (int)(stopwatch.ElapsedMilliseconds * 100 / totalMilliseconds);
                    Thread.Sleep(100);
                }

                progressBar.Done();

                Console.SetCursorPosition(0, cursorTop);
                Console.Write(new string(' ', 80));
                Console.SetCursorPosition(0, cursorTop);
            });
        }

        private void HandleDownloadingFile(object sender, DownloadFileEventHandler e)
        {
            progressBarTask.Wait();

            spinner.Text = "[Downloading] " + e.SourceUrl;
            spinner.Display();
        }

        private void HandleDownloadedFile(object sender, DownloadFileEventHandler e)
        {
            spinner.Stop();
            CustomConsole.WriteLineSuccess("[Done]");
            logFile.Write(string.Format("Downloaded file: {0} -> {1}", e.SourceUrl, e.DestinationFilePath));
        }
    }
}