using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class WaveDef
{
    [JsonProperty("enemy")] public string Enemy { get; set; }
    [JsonProperty("count")] public int Count { get; set; } = 1;
    [JsonProperty("minDistance")] public int MinDistance { get; set; } = 40;
    [JsonProperty("maxDistance")] public int MaxDistance { get; set; } = 60;
}
