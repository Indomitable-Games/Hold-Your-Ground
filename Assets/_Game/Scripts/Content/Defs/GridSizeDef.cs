using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class GridSizeDef
{
    [JsonProperty("width")] public int Width { get; set; } = 1;
    [JsonProperty("height")] public int Height { get; set; } = 1;
}
