using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HoldYourGround.Content.Defs;

public class ItemBehaviourDef
{
    /// <param name="Type">Key registered in the item behaviour registry, e.g. "fuelTank".</param>
    [JsonProperty("type")] public string Type { get; set; }
    [JsonExtensionData] public Dictionary<string, JToken> Settings { get; set; } = new();
}
