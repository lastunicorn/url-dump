using System.Collections.Generic;
using Newtonsoft.Json;

namespace DustInTheWind.UrlDump.Files
{
    public class Project
    {
        [JsonProperty]
        public List<Task> Tasks { get; set; }
    }
}