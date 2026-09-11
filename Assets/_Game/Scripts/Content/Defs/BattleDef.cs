using System.Collections.Generic;
using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class BattleDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("cave")] public CaveGenDef Cave { get; set; } = new();
    [JsonProperty("spawnArea")] public SpawnAreaDef SpawnArea { get; set; } = new();
    [JsonProperty("waves")] public List<WaveDef> Waves { get; set; } = new();
}
