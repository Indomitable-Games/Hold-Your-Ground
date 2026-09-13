using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class FlightDef
{
    /// <param name="HoverHeight">Units above the current target the enemy tries to hold while approaching.</param>
    [JsonProperty("hoverHeight")] public float HoverHeight { get; set; } = 4f;
}
