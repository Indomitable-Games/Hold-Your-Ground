using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class VisionDef
{
    [JsonProperty("height")] public float Height { get; set; } = 6f;
    [JsonProperty("offsetY")] public float OffsetY { get; set; }
    [JsonProperty("width")] public float Width { get; set; } = 0.5f;
}
