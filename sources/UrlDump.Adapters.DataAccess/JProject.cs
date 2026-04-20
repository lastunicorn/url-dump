using Newtonsoft.Json;

namespace DustInTheWind.UrlDump.Adapters.DataAccess;

internal class JProject
{
    [JsonProperty]
    public string BaseDirectory { get; set; }

    [JsonProperty]
    public List<JJob> Tasks { get; set; }
}