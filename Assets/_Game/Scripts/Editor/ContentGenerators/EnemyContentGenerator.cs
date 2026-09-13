using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class EnemyContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Enemies")]
    public static void Generate()
    {
        var enemies = new List<EnemyDef>
        {
            new()
            {
                Id = "zombie", Name = "Zombie", Prefab = "zombie",
                Health = 100, Speed = 2f, JumpForce = 5f, AttackRange = 1.2f, Damage = 10, AttacksPerSecond = 2f,
                Vision = new() { Height = 6f, OffsetY = 0f, Width = 0.5f },
            },
            new()
            {
                Id = "shooter_zombie", Name = "Shooter Zombie", Prefab = "shooter_zombie",
                Health = 80, Speed = 1.5f, JumpForce = 5f, AttackRange = 8f, Damage = 8, AttacksPerSecond = 0.5f,
                Vision = new() { Height = 6f, OffsetY = 1.5f, Width = 0.5f },
                Projectile = new() { Speed = 12f, Lifetime = 2f, MuzzleOffset = new() { X = 0.45f, Y = 2.6f }, UpwardAngle = 25f },
            },
            new()
            {
                Id = "giant", Name = "Giant", Prefab = "giant",
                Health = 400, Speed = 1f, JumpForce = 6f, AttackRange = 2.5f, Damage = 40, AttacksPerSecond = 0.5f,
                Vision = new() { Height = 8f, OffsetY = 2.5f, Width = 0.5f },
            },
            new()
            {
                Id = "flyer", Name = "Flyer", Prefab = "flyer",
                Health = 60, Speed = 3f, AttackRange = 7f, Damage = 6, AttacksPerSecond = 0.7f,
                Vision = new() { Height = 10f, OffsetY = 0f, Width = 0.5f },
                Flight = new() { HoverHeight = 4f },
                Projectile = new() { Speed = 15f, Lifetime = 2f, MuzzleOffset = new() { X = 0.9f, Y = 1.4f } },
            },
            new()
            {
                Id = "swarmer", Name = "Swarmer", Prefab = "swarmer",
                Health = 30, Speed = 4f, JumpForce = 6f, AttackRange = 1.5f, Damage = 5, AttacksPerSecond = 1.5f,
                Vision = new() { Height = 4f, OffsetY = 0.8f, Width = 0.5f },
            },
        };
        ContentWriter.Write("Enemies", "enemies", enemies);
    }
}
