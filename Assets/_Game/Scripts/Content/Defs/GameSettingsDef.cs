using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class GameSettingsDef
{
    [JsonProperty("ship")] public ShipDef Ship { get; set; } = new();
    [JsonProperty("mining")] public MiningDef Mining { get; set; } = new();
    [JsonProperty("miner")] public MinerDef Miner { get; set; } = new();
    [JsonProperty("battleCamera")] public BattleCameraDef BattleCamera { get; set; } = new();
}
