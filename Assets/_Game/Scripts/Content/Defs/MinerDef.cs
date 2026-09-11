using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class MinerDef
{
    [JsonProperty("walkSpeed")] public float WalkSpeed { get; set; } = 2f;
    [JsonProperty("runSpeed")] public float RunSpeed { get; set; } = 4f;
    [JsonProperty("jumpForce")] public float JumpForce { get; set; } = 5f;
    [JsonProperty("attackRange")] public float AttackRange { get; set; } = 3f;
}
