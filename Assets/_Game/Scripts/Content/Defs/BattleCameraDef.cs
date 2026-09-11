using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class BattleCameraDef
{
    [JsonProperty("zoomSpeed")] public float ZoomSpeed { get; set; } = 5f;
    [JsonProperty("minZoom")] public float MinZoom { get; set; } = 5f;
    [JsonProperty("maxZoom")] public float MaxZoom { get; set; } = 20f;
    [JsonProperty("panSpeed")] public float PanSpeed { get; set; } = 25f;
    [JsonProperty("smoothTime")] public float SmoothTime { get; set; } = 0.2f;
    /// <param name="EdgePanPixels">Pointer within this many pixels of a screen edge pans the camera.</param>
    [JsonProperty("edgePanPixels")] public float EdgePanPixels { get; set; } = 50f;
    [JsonProperty("minX")] public float MinX { get; set; } = -200f;
    [JsonProperty("maxX")] public float MaxX { get; set; } = 200f;
}
