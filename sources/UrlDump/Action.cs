using System;
using System.Collections.Generic;
using System.Linq;
using UrlDump.RetrievingFiles;

namespace UrlDump
{
    internal class Action
    {
        public void Execute()
        {
            IEnumerable<TaskInfo> taskInfos = CreateTasks();
            IEnumerable<Dumper> dumpers = GetDumpers(taskInfos);
            
            foreach (Dumper dumper in dumpers)
            {
                dumper.Run();
            }
        }

        private static IEnumerable<Dumper> GetDumpers(IEnumerable<TaskInfo> taskInfos)
        {
            IEnumerable<Dumper> dumpers = taskInfos
                .Select(x =>
                {
                    Dumper dumper = new Dumper(x);
                    dumper.DownloadingFile += HandleDownloadingFile;

                    return dumper;
                });
            return dumpers;
        }

        private static void HandleDownloadingFile(object sender, DownloadingFileEventHandler e)
        {
            Console.WriteLine("[Downloading] " + e.SourceUrl);
        }

        private static IEnumerable<TaskInfo> CreateTasks()
        {
            //return new TaskInfo
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_penrose_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\penrose",
            //    StartIndex = 20,
            //    EndIndex = 20
            //};

            //return new TaskInfo
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_altair_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\altair",
            //    StartIndex = 18,
            //    EndIndex = 100
            //};

            //return new TaskInfo
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_cairo_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\cairo",
            //    StartIndex = 3,
            //    EndIndex = 100
            //};

            //return new TaskInfo
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_laves_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\laves",
            //    StartIndex = 2,
            //    EndIndex = 100
            //};

            //new TaskInfo
            //{
            //    UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_rhomboid_b{0:000}.pdf",
            //    DestinationDirectory = @"c:\temp\rhomboid",
            //    StartIndex = 11,
            //    EndIndex = 100
            //}

            //return new[]
            //{
            //    new TaskInfo
            //    {
            //        UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_snowflake_b{0:000}.pdf",
            //        DestinationDirectory = @"c:\temp\snowflake",
            //        StartIndex = 2,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "http://krazydad.com/slitherlink/sfiles/sl_snubsquare_b{0:000}.pdf",
            //        DestinationDirectory = @"c:\temp\snubsquare",
            //        StartIndex = 2,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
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
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v1_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol01",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v2_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol02",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v3_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol03",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v4_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol04",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_6x6_v5_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\6x6 - vol05",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },


            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v1_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol01",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v2_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol02",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v3_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol03",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v4_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol04",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_8x8_v5_4pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\8x8 - vol05",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    },
            //};

            //return new[]
            //{
            //    new TaskInfo
            //    {
            //        UrlTemplate = "https://krazydad.com/battleships/sfiles/BSHIPS_10x10_v1_2pp_b{0}.pdf",
            //        DestinationDirectory = @"c:\temp\battleships\10x10 - vol01",
            //        StartIndex = 1,
            //        EndIndex = 100
            //    }
            //};

            return new[]
            {
                new TaskInfo
                {
                    UrlTemplate = "https://krazydad.com/slitherlink/sfiles/sl_d1_07x07_b{0:000}.pdf",
                    DestinationDirectory = @"c:\temp\slitherlinks\intermediate\7x7",
                    StartIndex = 1,
                    EndIndex = 400
                }
            };
        }
    }
}