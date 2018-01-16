using System.Collections.Generic;
using Newtonsoft.Json;

namespace DustInTheWind.UrlDump.Files
{
    public class Project
    {
        [JsonProperty]
        public string BaseDirectory { get; set; }

        [JsonProperty]
        public List<Task> Tasks { get; set; }
    }
}