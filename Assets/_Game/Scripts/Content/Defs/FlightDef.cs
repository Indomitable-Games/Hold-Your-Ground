using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class FlightDef
{
    // Units above the current target the enemy tries to hold while approaching.
    [JsonProperty("hoverHeight")] public float HoverHeight { get; set; } = 4f;
}
