using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class PlanetBattleDef
{
    /// <param name="Depth">World Y at which the drill falls into this cave. Negative, since the ship descends.</param>
    [JsonProperty("depth")] public int Depth { get; set; }
    [JsonProperty("battle")] public string Battle { get; set; }
}
