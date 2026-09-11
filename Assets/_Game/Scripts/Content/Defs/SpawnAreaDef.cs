using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class SpawnAreaDef
{
    [JsonProperty("floorWidth")] public int FloorWidth { get; set; } = 22;
    [JsonProperty("rampLength")] public int RampLength { get; set; } = 4;
    [JsonProperty("clearHeight")] public int ClearHeight { get; set; } = 4;
}
