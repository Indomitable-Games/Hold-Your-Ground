using Newtonsoft.Json;

namespace HoldYourGround.Content.Defs;

public class EnemyDef
{
    [JsonProperty("id")] public string Id { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    /// <param name="Prefab">Key matched against the enemy prefab table wired on the Battle scene controller.</param>
    [JsonProperty("prefab")] public string Prefab { get; set; }
    [JsonProperty("health")] public int Health { get; set; } = 100;
    [JsonProperty("speed")] public float Speed { get; set; } = 2f;
    [JsonProperty("jumpForce")] public float JumpForce { get; set; } = 5f;
    [JsonProperty("attackRange")] public float AttackRange { get; set; } = 1f;
    [JsonProperty("damage")] public int Damage { get; set; } = 10;
    [JsonProperty("attacksPerSecond")] public float AttacksPerSecond { get; set; } = 2f;
    [JsonProperty("vision")] public VisionDef Vision { get; set; } = new();
    /// <param name="Projectile">Null for melee enemies; required by ranged prefabs.</param>
    [JsonProperty("projectile")] public ProjectileDef Projectile { get; set; }
    /// <param name="Flight">Null for walkers; required by flying prefabs.</param>
    [JsonProperty("flight")] public FlightDef Flight { get; set; }
}
