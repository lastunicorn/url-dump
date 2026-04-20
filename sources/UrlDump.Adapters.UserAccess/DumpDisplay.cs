using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Controls.Spinners;
using DustInTheWind.ConsoleTools.Controls.Spinners.Templates;
using DustInTheWind.UrlDump.Ports.UserAccess;

namespace DustInTheWind.UrlDump.Adapters.UserAccess;

public class DumpDisplay : IDumpDisplay
{
    private readonly Spinner spinner = new(new StickSpinnerTemplate());
    private readonly ProgressBar progressBar = new();
    private int cursorTop;

    public void SkipFile(SkipFileInfo e)
    {
        CustomConsole.WriteLineWarning($"File skipped: {e.SourceUrl}");
    }

    public void StartSleeping(int milliseconds)
    {
        cursorTop = Console.CursorTop;

        progressBar.LabelText = $"Waiting {milliseconds,6}ms";
        progressBar.Display();
    }

    public void UpdateSleeping(int progressPercentage)
    {
        progressBar.Value = progressPercentage;
    }

    public void EndSleeping()
    {
        progressBar.Close();

        Console.SetCursorPosition(0, cursorTop);
        Console.Write(new string(' ', 80));
        Console.SetCursorPosition(0, cursorTop);
    }

    public void DownloadingFile(DownloadingFileInfo downloadingFileInfo)
    {
        spinner.Label = "[Downloading] " + downloadingFileInfo.SourceUrl;
        spinner.Display();
    }

    public void DownloadedFile(DownloadedFileInfo downloadedFileInfo)
    {
        spinner.Close();

        if (downloadedFileInfo.Exception == null)
            CustomConsole.WriteLineSuccess("[Done]");
        else
            CustomConsole.WriteLineError("[Failed]");
    }
}