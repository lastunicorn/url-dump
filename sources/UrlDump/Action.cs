// UrlDump
// Copyright (C) 2014-2018 Dust in the Wind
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

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Spinners;
using DustInTheWind.ConsoleTools.Spinners.Templates;
using DustInTheWind.UrlDump.RetrievingFiles;

namespace DustInTheWind.UrlDump
{
    internal class Action
    {
        private readonly Spinner spinner = new Spinner(new StickTemplate());
        private readonly ProgressBar progressBar = new ProgressBar();
        private Task progressBarTask;

        public void Execute()
        {
            IEnumerable<Dumper> dumpers = CreateTasks();

            foreach (Dumper dumper in dumpers)
            {
                dumper.StartSleep += HandleDumperStartSleep;
                dumper.DownloadingFile += HandleDownloadingFile;
                dumper.DownloadedFile += HandleDownloadedFile;

                try
                {
                    dumper.Run();
                }
                finally
                {
                    dumper.DownloadingFile -= HandleDownloadingFile;
                    dumper.DownloadedFile -= HandleDownloadedFile;
                }
            }
        }

        private void HandleDumperStartSleep(object sender, StartSleepEventHandler e)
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

                progressBar.Done();

                Console.SetCursorPosition(0, cursorTop);
                Console.Write(new string(' ', 80));
                Console.SetCursorPosition(0, cursorTop);
            });
        }

        private void HandleDownloadingFile(object sender, DownloadFileEventHandler e)
        {
            progressBarTask.Wait();

            spinner.Text = "[Downloading] " + e.SourceUrl;
            spinner.Display();
        }

        private void HandleDownloadedFile(object sender, DownloadFileEventHandler e)
        {
            spinner.Stop();
            CustomConsole.WriteLineSuccess(" [Done]");
        }

        private static IEnumerable<Dumper> CreateTasks()
        {
            //return new Dumper
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_penrose_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\penrose",
            //    StartIndex = 20,
            //    EndIndex = 20
            //};

            //return new Dumper
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_altair_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\altair",
            //    StartIndex = 18,
            //    EndIndex = 100
            //};

            //return new Dumper
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_cairo_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\cairo",
            //    StartIndex = 3,
            //    EndIndex = 100
            //};

            //return new Dumper
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_laves_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\laves",
            //    StartIndex = 2,
            //    EndIndex = 100
            //};

            //new Dumper
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_rhomboid_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\rhomboid",
            //    StartIndex = 11,
            //    EndIndex = 100
            //}

            //return new[]
            //{
            //    new Dumper
            //    {
            //        UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_snowflake_b{0:000}.pdf",
            //        DestinationDirectory = @"c:\temp\snowflake",
            //        StartIndex = 2,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_snubsquare_b{0:000}.pdf",
            //        DestinationDirectory = @"c:\temp\snubsquare",
            //        StartIndex = 2,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_variety_b{0:000}.pdf",
            //        DestinationDirectory = @"c:\temp\variety",
            //        StartIndex = 3,
            //        EndIndex = 100
            //    }
            //};

            // ----------------------------------------------------------------------------------------------------
            // Battleship
            // ----------------------------------------------------------------------------------------------------

            //return new[]
            //{
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v1_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol01",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v2_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol02",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v3_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol03",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v4_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol04",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v5_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol05",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },


            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v1_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol01",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v2_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol02",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v3_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol03",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v4_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol04",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v5_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol05",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //};

            //return new[]
            //{
            //    new Dumper
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_10x10_v1_2pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\10x10 - vol01",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    }
            //};

            return new[]
            {
                new Dumper
                {
                    UrlTemplate = "https://krazydad.com/slitherlink/sfiles/sl_d1_07x07_b{0:000}.pdf",
                    DestinationDirectory = @"c:\temp\slitherlinks\intermediate\7x7",
                    StartIndex = 1,
                    EndIndex = 400
                },
                new Dumper
                {
                    UrlTemplate = "https://krazydad.com/slitherlink/sfiles/sl_d1_10x10_b{0:000}.pdf",
                    DestinationDirectory = @"c:\temp\slitherlinks\intermediate\10x10",
                    StartIndex = 1,
                    EndIndex = 400
                },
                new Dumper
                {
                    UrlTemplate = "https://krazydad.com/slitherlink/sfiles/sl_d1_20x20_b{0:000}.pdf",
                    DestinationDirectory = @"c:\temp\slitherlinks\intermediate\20x20",
                    StartIndex = 1,
                    EndIndex = 400
                }
            };
        }
    }
}