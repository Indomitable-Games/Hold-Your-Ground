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
        };
        ContentWriter.Write("Enemies", "enemies", enemies);
    }
}
