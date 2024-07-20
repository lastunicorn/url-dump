using DustInTheWind.UrlDump.Ports.FileSystemAccess;

namespace DustInTheWind.UrlDump.Adapters.FileSystemAccess;

public class FileSystem : IFileSystem
{

    public void EnsureDirectory(string directoryPath)
    {
        if (directoryPath == null) throw new ArgumentNullException(nameof(directoryPath));

        if (!Directory.Exists(directoryPath))
            Directory.CreateDirectory(directoryPath);
    }

    public bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }
}