using System.Collections.Generic;
using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class ResourceDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("description")] public string Description { get; set; } = "";
    [JsonProperty("toughness")] public float Toughness { get; set; } = 1f;
    /// <param name="Tiles">Resources paths of Tile assets without extension, e.g. "Tile/TilePalette/OreTiles/Iron-1". Base rock lists [main, rareA, rareB]; ores list their variants.</param>
    [JsonProperty("tiles")] public List<string> Tiles { get; set; } = new();
    [JsonProperty("mainTileChance")] public float MainTileChance { get; set; } = 0.8f;
    [JsonProperty("isBase")] public bool IsBase { get; set; }
}
