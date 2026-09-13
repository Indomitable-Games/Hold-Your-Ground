using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class OffsetDef
{
    [JsonProperty("x")] public float X { get; set; }
    [JsonProperty("y")] public float Y { get; set; }
}
