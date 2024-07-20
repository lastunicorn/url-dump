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
using DustInTheWind.UrlDump.Ports.DataAccess;
using DustInTheWind.UrlDump.Ports.FileSystemAccess;
using DustInTheWind.UrlDump.Ports.LogAccess;
using DustInTheWind.UrlDump.Ports.UserAccess;
using DustInTheWind.UrlDump.Ports.WebAccess;
using MediatR;

namespace DustInTheWind.UrlDump.Application.Retrieve;

internal class RetrieveUseCase : IRequestHandler<RetrieveRequest>
{
    private readonly IJobRepository jobRepository;
    private readonly ILog log;
    private readonly IWeb web;
    private readonly IDumpDisplay dumpDisplay;
    private readonly IFileSystem fileSystem;

    public RetrieveUseCase(IJobRepository jobRepository, ILog log, IWeb web, IDumpDisplay dumpDisplay, IFileSystem fileSystem)
    {
        this.jobRepository = jobRepository ?? throw new ArgumentNullException(nameof(jobRepository));
        this.log = log ?? throw new ArgumentNullException(nameof(log));
        this.web = web ?? throw new ArgumentNullException(nameof(web));
        this.dumpDisplay = dumpDisplay ?? throw new ArgumentNullException(nameof(dumpDisplay));
        this.fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
    }

    public Task Handle(RetrieveRequest request, CancellationToken cancellationToken)
    {
        try
        {
            IEnumerable<JobExecution> jobExecutions = jobRepository.GetAll(request.ConfigFileName)
                .Select(x => new JobExecution(x));

            foreach (JobExecution jobExecution in jobExecutions)
                Run(jobExecution);

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            log.Write(ex);
            throw;
        }
    }

    private void Run(JobExecution jobExecution)
    {
        while (jobExecution.MoveNext())
        {
            fileSystem.EnsureDirectory(jobExecution.DestinationDirectory);

            if (fileSystem.FileExists(jobExecution.DestinationFilePath))
            {
                log.Write($"Skip file: {jobExecution.SourceUrl} -> {jobExecution.DestinationFilePath}");

                AnnounceSkipEvent(jobExecution);
                continue;
            }

            if (jobExecution.SleepMilliseconds > 0)
            {
                AnnounceStartSleeping(jobExecution.SleepMilliseconds);

                Stopwatch stopwatch = Stopwatch.StartNew();

                while (stopwatch.ElapsedMilliseconds < jobExecution.SleepMilliseconds)
                {
                    int progress = (int)(stopwatch.ElapsedMilliseconds * 100 / jobExecution.SleepMilliseconds);
                    AnnounceUpdateSleeping(progress);

                    Thread.Sleep(100);
                }

                AnnounceUpdateSleeping(100);
                AnnounceEndSleeping();
            }

            AnnounceDownloadingFile(jobExecution);

            try
            {
                web.GetFile(jobExecution.SourceUrl, jobExecution.DestinationFilePath);
                log.Write($"Downloaded file: {jobExecution.SourceUrl} -> {jobExecution.DestinationFilePath}");

                AnnounceDownloadedFile(jobExecution);
            }
            catch (Exception ex)
            {
                AnnounceDownloadedFile(jobExecution, ex);
                throw;
            }
        }
    }

    private void AnnounceSkipEvent(JobExecution jobExecution)
    {
        SkipFileInfo skipFileInfo = new()
        {
            SourceUrl = jobExecution.SourceUrl,
            DestinationFilePath = jobExecution.DestinationFilePath
        };

        dumpDisplay.SkipFile(skipFileInfo);
    }

    private void AnnounceStartSleeping(int millisecondsTimeout)
    {
        dumpDisplay.StartSleeping(millisecondsTimeout);
    }

    private void AnnounceUpdateSleeping(int progressPercentage)
    {
        dumpDisplay.UpdateSleeping(progressPercentage);
    }

    private void AnnounceEndSleeping()
    {
        dumpDisplay.EndSleeping();
    }

    private void AnnounceDownloadingFile(JobExecution jobExecution)
    {
        DownloadingFileInfo downloadingFileInfo = new()
        {
            SourceUrl = jobExecution.SourceUrl,
            DestinationFilePath = jobExecution.DestinationFilePath
        };

        dumpDisplay.DownloadingFile(downloadingFileInfo);
    }

    private void AnnounceDownloadedFile(JobExecution jobExecution, Exception ex = null)
    {
        DownloadedFileInfo downloadedFileInfo = new()
        {
            SourceUrl = jobExecution.SourceUrl,
            DestinationFilePath = jobExecution.DestinationFilePath,
            Exception = ex
        };

        dumpDisplay.DownloadedFile(downloadedFileInfo);
    }
}