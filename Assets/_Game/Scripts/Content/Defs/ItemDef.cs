using System.Collections.Generic;
using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class ItemDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("description")] public string Description { get; set; } = "";
    [JsonProperty("cost")] public Dictionary<string, int> Cost { get; set; } = new();
    [JsonProperty("size")] public GridSizeDef Size { get; set; } = new();
    [JsonProperty("faction")] public string Faction { get; set; }
    [JsonProperty("research")] public string Research { get; set; }
    [JsonProperty("behaviours")] public List<ItemBehaviourDef> Behaviours { get; set; } = new();
}
