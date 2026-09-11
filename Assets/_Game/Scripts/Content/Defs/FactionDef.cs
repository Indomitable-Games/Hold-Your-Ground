using System.Collections.Generic;
using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class FactionDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("description")] public string Description { get; set; } = "";
    [JsonProperty("icon")] public string Icon { get; set; }
    [JsonProperty("research")] public List<ResearchDef> Research { get; set; } = new();
}
