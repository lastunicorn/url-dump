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

using DustInTheWind.UrlDump.Ports.WebAccess;

namespace DustInTheWind.UrlDump.Domain.RetrievingFiles;

public class Dumper
{
    public IWebFileProvider WebFileProvider { get; set; }

    public string UrlTemplate { get; set; }

    public string DestinationDirectory { get; set; }

    public int StartIndex { get; set; }

    public int EndIndex { get; set; }

    public int MinSleep { get; set; }

    public int MaxSleep { get; set; }

    public event EventHandler<StartSleepEventArgs> StartSleep;

    public event EventHandler<DownloadingFileEventArgs> DownloadingFile;

    public event EventHandler<DownloadedFileEventArgs> DownloadedFile;

    public event EventHandler<SkipFileEventArgs> SkipFile;

    public void Run()
    {
        if (MinSleep < 0 || MaxSleep < 0 || MinSleep > MaxSleep)
            throw new ApplicationException("Invalid MinSleep and/or MaxSleep values.");

        if (!Directory.Exists(DestinationDirectory))
            Directory.CreateDirectory(DestinationDirectory);

        List<int> indexes = Enumerable.Range(StartIndex, EndIndex - StartIndex + 1)
            .ToList();

        //indexes.Shuffle();

        Random random = new();

        foreach (int i in indexes)
        {
            string url = CreateUrl(i);
            string destinationFilePath = GetDestinationFilePath(url);

            if (File.Exists(destinationFilePath))
            {
                SkipFileEventArgs args = new()
                {
                    SourceUrl = url,
                    DestinationFilePath = destinationFilePath
                };
                OnSkipFile(args);

                continue;
            }

            if (MinSleep > 0 || MaxSleep > 0)
                Sleep(random);

            DownloadingFileEventArgs downloadingFileEventArgs = new()
            {
                SourceUrl = url,
                DestinationFilePath = destinationFilePath
            };
            OnDownloadingFile(downloadingFileEventArgs);

            try
            {
                WebFileProvider.GetFile(url, destinationFilePath);

                DownloadedFileEventArgs downloadedFileEventArgs = new()
                {
                    SourceUrl = url,
                    DestinationFilePath = destinationFilePath
                };
                OnDownloadedFile(downloadedFileEventArgs);
            }
            catch (Exception ex)
            {
                DownloadedFileEventArgs downloadedFileEventArgs = new()
                {
                    SourceUrl = url,
                    DestinationFilePath = destinationFilePath,
                    Exception = ex
                };
                OnDownloadedFile(downloadedFileEventArgs);

                throw;
            }
        }
    }

    private void Sleep(Random random)
    {
        int millisecondsTimeout = random.Next(MinSleep, MaxSleep);

        OnStartSleep(new StartSleepEventArgs(millisecondsTimeout));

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

//public class Dumper
//{
//    public IWebFileProvider WebFileProvider { get; set; }

//    public string UrlTemplate { get; set; }

//    public string DestinationDirectory { get; set; }

//    public int StartIndex { get; set; }

//    public int EndIndex { get; set; }

//    public int MinSleep { get; set; }

//    public int MaxSleep { get; set; }

//    public event EventHandler<StartSleepEventArgs> StartSleep;

//    public event EventHandler<DownloadingFileEventArgs> DownloadingFile;

//    public event EventHandler<DownloadedFileEventArgs> DownloadedFile;

//    public event EventHandler<SkipFileEventArgs> SkipFile;

//    public void Run()
//    {
//        if (MinSleep < 0 || MaxSleep < 0 || MinSleep > MaxSleep)
//            throw new ApplicationException("Invalid MinSleep and/or MaxSleep values.");

//        if (!Directory.Exists(DestinationDirectory))
//            Directory.CreateDirectory(DestinationDirectory);

//        List<int> indexes = Enumerable.Range(StartIndex, EndIndex - StartIndex + 1)
//            .ToList();

//        //indexes.Shuffle();

//        Random random = new();

//        foreach (int i in indexes)
//        {
//            string url = CreateUrl(i);
//            string destinationFilePath = GetDestinationFilePath(url);

//            if (File.Exists(destinationFilePath))
//            {
//                SkipFileEventArgs args = new()
//                {
//                    SourceUrl = url,
//                    DestinationFilePath = destinationFilePath
//                };
//                OnSkipFile(args);

//                continue;
//            }

//            if (MinSleep > 0 || MaxSleep > 0)
//                Sleep(random);

//            DownloadingFileEventArgs downloadingFileEventArgs = new()
//            {
//                SourceUrl = url,
//                DestinationFilePath = destinationFilePath
//            };
//            OnDownloadingFile(downloadingFileEventArgs);

//            try
//            {
//                WebFileProvider.GetFile(url, destinationFilePath);

//                DownloadedFileEventArgs downloadedFileEventArgs = new()
//                {
//                    SourceUrl = url,
//                    DestinationFilePath = destinationFilePath
//                };
//                OnDownloadedFile(downloadedFileEventArgs);
//            }
//            catch (Exception ex)
//            {
//                DownloadedFileEventArgs downloadedFileEventArgs = new()
//                {
//                    SourceUrl = url,
//                    DestinationFilePath = destinationFilePath,
//                    Exception = ex
//                };
//                OnDownloadedFile(downloadedFileEventArgs);

//                throw;
//            }
//        }
//    }

//    private void Sleep(Random random)
//    {
//        int millisecondsTimeout = random.Next(MinSleep, MaxSleep);

//        OnStartSleep(new StartSleepEventArgs(millisecondsTimeout));

//        Thread.Sleep(millisecondsTimeout);
//    }

//    private string GetDestinationFilePath(string url)
//    {
//        string fileName = Path.GetFileName(url);
//        return Path.Combine(DestinationDirectory, fileName);
//    }

//    private string CreateUrl(int i)
//    {
//        return string.Format(UrlTemplate, i);
//    }

//    private void OnDownloadingFile(DownloadingFileEventArgs e)
//    {
//        DownloadingFile?.Invoke(this, e);
//    }

//    protected virtual void OnDownloadedFile(DownloadedFileEventArgs e)
//    {
//        DownloadedFile?.Invoke(this, e);
//    }

//    protected virtual void OnStartSleep(StartSleepEventArgs e)
//    {
//        StartSleep?.Invoke(this, e);
//    }

//    protected virtual void OnSkipFile(SkipFileEventArgs e)
//    {
//        SkipFile?.Invoke(this, e);
//    }
//}