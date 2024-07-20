namespace DustInTheWind.UrlDump.Ports.UserAccess;

public interface IDumpDisplay
{
    void SkipFile(SkipFileInfo skipFileInfo);

    void StartSleeping(int milliseconds);

    void UpdateSleeping(int progressPercentage);

    void EndSleeping();

    void DownloadingFile(DownloadingFileInfo downloadingFileInfo);

    void DownloadedFile(DownloadedFileInfo downloadedFileInfo);
}