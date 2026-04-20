namespace DustInTheWind.UrlDump.Ports.FileSystemAccess;

public interface IFileSystem
{
    void EnsureDirectory(string directoryPath);

    bool FileExists(string filePath);
}