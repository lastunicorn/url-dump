using Newtonsoft.Json;

namespace DustInTheWind.UrlDump.Files
{
    public class Task
    {
        [JsonProperty]
        public string UrlTemplate { get; set; }

        [JsonProperty]
        public string DestinationDirectory { get; set; }

        [JsonProperty]
        public int StartIndex { get; set; }

        [JsonProperty]
        public int EndIndex { get; set; }

        [JsonProperty]
        public int MinSleep { get; set; }

        [JsonProperty]
        public int MaxSleep { get; set; }
    }
}