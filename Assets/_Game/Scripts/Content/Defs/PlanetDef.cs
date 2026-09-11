using System.Collections.Generic;
using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class PlanetDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("description")] public string Description { get; set; } = "";
    [JsonProperty("seed")] public int Seed { get; set; }
    [JsonProperty("baseRock")] public string BaseRock { get; set; }
    [JsonProperty("ores")] public List<OreSpawnDef> Ores { get; set; } = new();
    /// <param name="VeinHeight">0..1 exclusive. Vein-location noise below this value is base rock; above it is ore.</param>
    [JsonProperty("veinHeight")] public float VeinHeight { get; set; } = 0.65f;
    [JsonProperty("noise")] public NoiseDef Noise { get; set; } = new();
    [JsonProperty("battles")] public List<PlanetBattleDef> Battles { get; set; } = new();
}
