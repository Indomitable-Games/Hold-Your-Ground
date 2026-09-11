using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class ShipDef
{
    [JsonProperty("speed")] public float Speed { get; set; } = 10f;
    [JsonProperty("turnRadius")] public float TurnRadius { get; set; } = 75f;
    [JsonProperty("turnSpeed")] public float TurnSpeed { get; set; } = 0.8f;
    [JsonProperty("fuel")] public int Fuel { get; set; } = 5000;
    [JsonProperty("sharpness")] public int Sharpness { get; set; } = 100;
}
