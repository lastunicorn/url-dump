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