using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class MiningDef
{
    /// <param name="ChunkTileRadius">Tiles of world kept generated around the drill on each side; chunk size derives from it.</param>
    [JsonProperty("chunkTileRadius")] public int ChunkTileRadius { get; set; } = 20;
    [JsonProperty("initialChunkDistance")] public int InitialChunkDistance { get; set; } = 5;
    [JsonProperty("keepChunks")] public int KeepChunks { get; set; } = 25;
    [JsonProperty("battleTriggerMargin")] public int BattleTriggerMargin { get; set; } = 10;
}
