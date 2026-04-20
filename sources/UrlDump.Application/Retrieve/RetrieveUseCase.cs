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
using DustInTheWind.UrlDump.Domain;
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
            IEnumerable<JobInstance> jobInstances = jobRepository.GetAll(request.ConfigFileName)
                .SelectMany(x=> x.GenerateInstances());
    
            foreach (JobInstance jobInstance in jobInstances)
                RunJob(jobInstance);
    
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            log.Write(ex);
            throw;
        }
    }

    private void RunJob(JobInstance jobInstance)
    {
        EnsureDirectory(jobInstance);

        if (fileSystem.FileExists(jobInstance.DestinationFilePath))
        {
            Skip(jobInstance);
            return;
        }
    
        Sleep(jobInstance.SleepMilliseconds);
        DownloadFile(jobInstance);
    }

    private void EnsureDirectory(JobInstance jobInstance)
    {
        string destinationDirectory = Path.GetDirectoryName(jobInstance.DestinationFilePath);
        fileSystem.EnsureDirectory(destinationDirectory);
    }

    private void Skip(JobInstance jobInstance)
    {
        log.Write($"Skip file: {jobInstance.SourceUrl} -> {jobInstance.DestinationFilePath}");

        dumpDisplay.SkipFile(new SkipFileInfo
        {
            SourceUrl = jobInstance.SourceUrl,
            DestinationFilePath = jobInstance.DestinationFilePath
        });
    }

    private void Sleep(int sleepMilliseconds)
    {
        if (sleepMilliseconds <= 0)
            return;
        
        dumpDisplay.StartSleeping(sleepMilliseconds);
    
        Stopwatch stopwatch = Stopwatch.StartNew();
    
        while (stopwatch.ElapsedMilliseconds < sleepMilliseconds)
        {
            int progress = (int)(stopwatch.ElapsedMilliseconds * 100 / sleepMilliseconds);
            dumpDisplay.UpdateSleeping(progress);
    
            Thread.Sleep(100);
        }
    
        dumpDisplay.UpdateSleeping(100);
        dumpDisplay.EndSleeping();
    }

    private void DownloadFile(JobInstance jobInstance)
    {
        dumpDisplay.DownloadingFile(new DownloadingFileInfo
        {
            SourceUrl = jobInstance.SourceUrl,
            DestinationFilePath = jobInstance.DestinationFilePath
        });

        try
        {
            web.GetFile(jobInstance.SourceUrl, jobInstance.DestinationFilePath);
            log.Write($"Downloaded file: {jobInstance.SourceUrl} -> {jobInstance.DestinationFilePath}");
    
            dumpDisplay.DownloadedFile(new DownloadedFileInfo
            {
                SourceUrl = jobInstance.SourceUrl,
                DestinationFilePath = jobInstance.DestinationFilePath,
                Exception = null
            });
        }
        catch (Exception ex)
        {
            dumpDisplay.DownloadedFile(new DownloadedFileInfo
            {
                SourceUrl = jobInstance.SourceUrl,
                DestinationFilePath = jobInstance.DestinationFilePath,
                Exception = ex
            });
            throw;
        }
    }
}