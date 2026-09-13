using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class ProjectileDef
{
    [JsonProperty("speed")] public float Speed { get; set; } = 10f;
    [JsonProperty("lifetime")] public float Lifetime { get; set; } = 3f;
    /// <param name="MuzzleOffset">Where the shot leaves the body, in units from the feet, facing right; mirrored when facing left.</param>
    [JsonProperty("muzzleOffset")] public OffsetDef MuzzleOffset { get; set; } = new();
    /// <param name="UpwardAngle">Target elevation (degrees above the muzzle) at or beyond which the enemy uses its upward shot.</param>
    [JsonProperty("upwardAngle")] public float UpwardAngle { get; set; } = 25f;
}
