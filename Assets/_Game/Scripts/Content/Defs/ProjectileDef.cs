using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class ProjectileDef
{
    [JsonProperty("speed")] public float Speed { get; set; } = 10f;
    [JsonProperty("lifetime")] public float Lifetime { get; set; } = 3f;
    // Where the shot leaves the body, in units from the feet, facing right; mirrored when facing left.
    [JsonProperty("muzzleOffset")] public OffsetDef MuzzleOffset { get; set; } = new();
    // Target elevation (degrees above the muzzle) at or beyond which the enemy uses its upward shot.
    [JsonProperty("upwardAngle")] public float UpwardAngle { get; set; } = 25f;
}
