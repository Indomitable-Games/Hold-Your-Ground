using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class CaveGenDef
{
    [JsonProperty("width")] public int Width { get; set; } = 500;
    [JsonProperty("height")] public int Height { get; set; } = 100;
    [JsonProperty("caveHeight")] public int CaveHeight { get; set; } = 15;
    [JsonProperty("octaves")] public int Octaves { get; set; } = 50;
    [JsonProperty("minFrequency")] public float MinFrequency { get; set; } = 0.2f;
    [JsonProperty("maxFrequency")] public float MaxFrequency { get; set; } = 1f;
    [JsonProperty("minAmplitude")] public int MinAmplitude { get; set; }
    [JsonProperty("maxAmplitude")] public int MaxAmplitude { get; set; } = 4;
    [JsonProperty("period")] public float Period { get; set; } = 0.1f;
}
