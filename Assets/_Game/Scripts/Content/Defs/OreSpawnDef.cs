using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class OreSpawnDef
{
    [JsonProperty("resource")] public string Resource { get; set; }
    [JsonProperty("spawnChance")] public float SpawnChance { get; set; } = 1f;
}
