// URL Dump
// Copyright (C) 2014-2024 Dust in the Wind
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

using System.Diagnostics;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Controls.Spinners;
using DustInTheWind.ConsoleTools.Controls.Spinners.Templates;
using DustInTheWind.UrlDump.Domain.RetrievingFiles;
using DustInTheWind.UrlDump.Ports.DataAccess;
using DustInTheWind.UrlDump.Ports.LogAccess;
using DustInTheWind.UrlDump.Ports.WebAccess;
using MediatR;

namespace DustInTheWind.UrlDump.Application.Retrieve;

public class DumperObserver
{
    private readonly Dumper dumper;

    public DumperObserver(Dumper dumper)
    {
        this.dumper = dumper ?? throw new ArgumentNullException(nameof(dumper));

        //dumper
    }
}

internal class RetrieveUseCase : IRequestHandler<RetrieveRequest>
{
    private readonly IJobRepository jobRepository;
    private readonly ILogFile logFile;
    private readonly IWebFileProvider webFileProvider;
    private readonly Spinner spinner = new(new StickSpinnerTemplate());
    private readonly ProgressBar progressBar = new();
    private Task progressBarTask;

    public RetrieveUseCase(IJobRepository jobRepository, ILogFile logFile, IWebFileProvider webFileProvider)
    {
        this.jobRepository = jobRepository ?? throw new ArgumentNullException(nameof(jobRepository));
        this.logFile = logFile ?? throw new ArgumentNullException(nameof(logFile));
        this.webFileProvider = webFileProvider ?? throw new ArgumentNullException(nameof(webFileProvider));
    }

    public Task Handle(RetrieveRequest request, CancellationToken cancellationToken)
    {
        try
        {
            IEnumerable<Dumper> dumpers = jobRepository.GetAll(request.ConfigFileName)
                .Select(x => new Dumper
                {
                    UrlTemplate = x.UrlTemplate,
                    StartIndex = x.StartIndex,
                    EndIndex = x.EndIndex,
                    DestinationDirectory = x.DestinationDirectory,
                    MinSleep = x.MinSleep,
                    MaxSleep = x.MaxSleep
                });

            foreach (Dumper dumper in dumpers)
            {
                dumper.WebFileProvider = webFileProvider;

                dumper.StartSleep += HandleDumperStartSleep;
                dumper.DownloadingFile += HandleDownloadingFile;
                dumper.DownloadedFile += HandleDownloadedFile;
                dumper.SkipFile += HandleDumperSkipFile;

                try
                {
                    dumper.Run();
                }
                catch (Exception ex)
                {
                    logFile.Write(ex);
                }
                finally
                {
                    dumper.StartSleep -= HandleDumperStartSleep;
                    dumper.DownloadingFile -= HandleDownloadingFile;
                    dumper.DownloadedFile -= HandleDownloadedFile;
                    dumper.SkipFile -= HandleDumperSkipFile;
                }
            }
        }
        catch (Exception ex)
        {
            logFile.Write(ex);
            throw;
        }

        return Task.CompletedTask;
    }

    private void HandleDumperStartSleep(object sender, StartSleepEventArgs e)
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

            progressBar.Close();

            Console.SetCursorPosition(0, cursorTop);
            Console.Write(new string(' ', 80));
            Console.SetCursorPosition(0, cursorTop);
        });
    }

    private void HandleDownloadingFile(object sender, DownloadingFileEventArgs e)
    {
        //progressBarTask.Wait();

        spinner.Label = "[Downloading] " + e.SourceUrl;
        spinner.Display();
    }

    private void HandleDownloadedFile(object sender, DownloadedFileEventArgs e)
    {
        spinner.Close();

        if (e.Exception == null)
        {
            CustomConsole.WriteLineSuccess("[Done]");
            logFile.Write(string.Format("Downloaded file: {0} -> {1}", e.SourceUrl, e.DestinationFilePath));
        }
        else
        {
            CustomConsole.WriteLineError("[Failed]");
        }
    }

    private void HandleDumperSkipFile(object sender, SkipFileEventArgs e)
    {
        CustomConsole.WriteLineWarning("File skipped: " + e.SourceUrl);
        logFile.Write(string.Format("Skip file: {0} -> {1}", e.SourceUrl, e.DestinationFilePath));
    }
}