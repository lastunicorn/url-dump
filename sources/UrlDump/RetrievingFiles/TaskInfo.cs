namespace UrlDump.RetrievingFiles
{
    internal class TaskInfo
    {
        public string UrlTemplate { get; set; }
        public string DestinationDirectory { get; set; }
        public int StartIndex { get; set; }
        public int EndIndex { get; set; }
    }
}