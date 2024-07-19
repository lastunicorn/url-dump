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

using DustInTheWind.UrlDump.Domain.RetrievingFiles;
using DustInTheWind.UrlDump.Ports.DataAccess;
using DustInTheWind.UrlDump.Ports.WebAccess;

namespace DustInTheWind.UrlDump.Application.Retrieve;

public class Dumper
{
    public IWebFileProvider WebFileProvider { get; set; }

    public List<Job> Jobs { get; set; }

    public event EventHandler<StartSleepEventArgs> StartSleep;

    public event EventHandler<DownloadingFileEventArgs> DownloadingFile;

    public event EventHandler<DownloadedFileEventArgs> DownloadedFile;

    public event EventHandler<SkipFileEventArgs> SkipFile;

    public void Run()
    {
        IEnumerable<JobExecution> jobExecutions = Jobs
            .Select(x => new JobExecution(x));

        foreach (JobExecution jobExecution in jobExecutions) 
            Run(jobExecution);
    }

    internal void Run(JobExecution jobExecution)
    {
        while (jobExecution.MoveNext())
        {
            EnsureDirectory(jobExecution.DestinationDirectory);

            if (File.Exists(jobExecution.DestinationFilePath))
            {
                RaiseSkipEvent(jobExecution);
                continue;
            }

            if (jobExecution.SleepMilliseconds > 0)
                Sleep(jobExecution.SleepMilliseconds);

            RaiseDownloadingFile(jobExecution);

            try
            {
                WebFileProvider.GetFile(jobExecution.SourceUrl, jobExecution.DestinationFilePath);
                RaiseDownloadedFile(jobExecution);
            }
            catch (Exception ex)
            {
                RaiseDownloadedFile(jobExecution, ex);
                throw;
            }
        }
    }

    private void RaiseSkipEvent(JobExecution jobExecution)
    {
        SkipFileEventArgs args = new()
        {
            SourceUrl = jobExecution.SourceUrl,
            DestinationFilePath = jobExecution.DestinationFilePath
        };

        OnSkipFile(args);
    }

    private void RaiseDownloadingFile(JobExecution jobExecution)
    {
        DownloadingFileEventArgs downloadingFileEventArgs = new()
        {
            SourceUrl = jobExecution.SourceUrl,
            DestinationFilePath = jobExecution.DestinationFilePath
        };

        OnDownloadingFile(downloadingFileEventArgs);
    }

    private void RaiseDownloadedFile(JobExecution jobExecution, Exception ex = null)
    {
        DownloadedFileEventArgs downloadedFileEventArgs = new()
        {
            SourceUrl = jobExecution.SourceUrl,
            DestinationFilePath = jobExecution.DestinationFilePath,
            Exception = ex
        };

        OnDownloadedFile(downloadedFileEventArgs);
    }

    private static void EnsureDirectory(string directoryPath)
    {
        if (string.IsNullOrEmpty(directoryPath))
            return;

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);
    }

    private void Sleep(int millisecondsTimeout)
    {
        StartSleepEventArgs eventArgs = new(millisecondsTimeout);
        OnStartSleep(eventArgs);

        Thread.Sleep(millisecondsTimeout);
    }

    private void OnDownloadingFile(DownloadingFileEventArgs e)
    {
        DownloadingFile?.Invoke(this, e);
    }

    protected virtual void OnDownloadedFile(DownloadedFileEventArgs e)
    {
        DownloadedFile?.Invoke(this, e);
    }

    protected virtual void OnStartSleep(StartSleepEventArgs e)
    {
        StartSleep?.Invoke(this, e);
    }

    protected virtual void OnSkipFile(SkipFileEventArgs e)
    {
        SkipFile?.Invoke(this, e);
    }
}