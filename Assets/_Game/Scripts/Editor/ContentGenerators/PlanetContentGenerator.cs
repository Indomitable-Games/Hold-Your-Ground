using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class PlanetContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Planets")]
    public static void Generate()
    {
        var planets = new List<PlanetDef>
        {
            new()
            {
                Id = "sample_planet",
                Name = "Sample Planet",
                Description = "A rocky world with iron, gold and copper veins.",
                Seed = 42,
                BaseRock = "stone",
                Ores = new()
                {
                    new() { Resource = "iron", SpawnChance = 0.5f },
                    new() { Resource = "gold", SpawnChance = 0.3f },
                    new() { Resource = "copper", SpawnChance = 0.8f },
                },
                VeinHeight = 0.65f,
                Noise = new()
                {
                    Frequency = 0.015f,
                    NoiseType = FastNoiseLite.NoiseType.OpenSimplex2,
                    FractalType = FastNoiseLite.FractalType.FBm,
                    Octaves = 5,
                    Lacunarity = 2f,
                    Gain = 0.5f,
                    WeightedStrength = 0.8f,
                    PingPongStrength = 1.5f,
                    CellularDistanceFunction = FastNoiseLite.CellularDistanceFunction.Euclidean,
                    CellularReturnType = FastNoiseLite.CellularReturnType.CellValue,
                    CellularJitter = 0.45f,
                    DomainWarpType = FastNoiseLite.DomainWarpType.OpenSimplex2,
                    DomainWarpAmp = 20f,
                },
                Battles = new()
                {
                    new() { Depth = -10000, Battle = "cave_ambush" },
                    new() { Depth = -20000, Battle = "cave_ambush" },
                    new() { Depth = -30000, Battle = "cave_ambush" },
                },
            },
        };
        ContentWriter.Write("Planets", "planets", planets);
    }
}
