using System.Collections.Generic;
using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class ResearchDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("description")] public string Description { get; set; } = "";
    [JsonProperty("cost")] public Dictionary<string, int> Cost { get; set; } = new();
    [JsonProperty("parents")] public List<string> Parents { get; set; } = new();
    [JsonProperty("children")] public List<string> Children { get; set; } = new();
}
