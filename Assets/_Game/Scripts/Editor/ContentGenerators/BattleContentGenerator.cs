using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class BattleContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Battles")]
    public static void Generate()
    {
        var battles = new List<BattleDef>
        {
            new()
            {
                Id = "cave_ambush",
                Name = "Cave Ambush",
                Cave = new()
                {
                    Width = 500, Height = 100, CaveHeight = 15, Octaves = 50,
                    MinFrequency = 0.2f, MaxFrequency = 1f, MinAmplitude = 0, MaxAmplitude = 4, Period = 0.1f,
                },
                SpawnArea = new() { FloorWidth = 22, RampLength = 4, ClearHeight = 4 },
                Waves = new()
                {
                    new() { Enemy = "zombie", Count = 5, MinDistance = 91, MaxDistance = 119 },
                    new() { Enemy = "shooter_zombie", Count = 2, MinDistance = 100, MaxDistance = 119 },
                    new() { Enemy = "giant", Count = 1, MinDistance = 110, MaxDistance = 119 },
                    new() { Enemy = "flyer", Count = 2, MinDistance = 95, MaxDistance = 119 },
                    new() { Enemy = "swarmer", Count = 6, MinDistance = 91, MaxDistance = 105 },
                },
            },
        };
        ContentWriter.Write("Battles", "battles", battles);
    }
}
