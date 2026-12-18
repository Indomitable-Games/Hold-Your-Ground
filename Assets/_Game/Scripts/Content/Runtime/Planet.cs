using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Content.Runtime;

public class Planet
{
    private const int SeedSpread = 1;

    private readonly FastNoiseLite baseRockNoise;
    private readonly FastNoiseLite veinLocationNoise;
    private readonly FastNoiseLite veinTypeNoise;
    private readonly float veinHeight;
    private readonly float totalOreSpawnChance;

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public int Seed { get; }
    public Resource BaseRock { get; }
    public IReadOnlyList<Ore> Ores { get; }
    public IReadOnlyList<PlanetBattle> Battles { get; }

    public Planet(PlanetDef def, Resource baseRock, IReadOnlyList<Ore> bakedOres, IReadOnlyList<PlanetBattle> battles)
    {
        Id = def.Id;
        Name = def.Name;
        Description = def.Description;
        Seed = def.Seed;
        BaseRock = baseRock;
        Ores = bakedOres;
        Battles = battles;
        veinHeight = def.VeinHeight;

        // Three independent noise fields from one seed: where veins are, which ore a vein is, and base-rock variation.
        veinLocationNoise = def.Noise.CreateGenerator(def.Seed);
        veinTypeNoise = def.Noise.CreateGenerator(def.Seed + SeedSpread, frequencyScale: 0.5f);
        baseRockNoise = def.Noise.CreateGenerator(def.Seed - SeedSpread, frequencyScale: 7f);

        foreach (var ore in Ores)
            totalOreSpawnChance += ore.SpawnChance;
    }

    public Tile GetTile(int x, int y)
    {
        float veinLocation = Normalize(veinLocationNoise.GetNoise(x, y));
        if (veinLocation < veinHeight || Ores.Count == 0)
            return PickBaseRockVariant(x, y);

        float veinType = Normalize(veinTypeNoise.GetNoise(x, y));
        float weighted = veinType * totalOreSpawnChance;
        float cumulative = 0f;
        // Indexed so the worker threads generating chunks don't box an enumerator for every vein tile.
        for (int i = 0; i < Ores.Count; i++)
        {
            var ore = Ores[i];
            cumulative += ore.SpawnChance;
            if (weighted <= cumulative)
                return PickVariant(ore.Resource, veinType);
        }
        return Ores[^1].Resource.Tiles[0];
    }

    private Tile PickBaseRockVariant(int x, int y)
    {
        var tiles = BaseRock.Tiles;
        if (tiles.Count < 3)
            return tiles[0];

        float rareBand = (1f - BaseRock.MainTileChance) / 2f;
        float rock = Normalize(baseRockNoise.GetNoise(x, y));
        if (rock >= 1f - rareBand) return tiles[1];
        if (rock < rareBand) return tiles[2];
        return tiles[0];
    }

    private static Tile PickVariant(Resource ore, float noise)
    {
        int index = (int)(noise * 10000) % ore.Tiles.Count;
        return ore.Tiles[index];
    }

    private static float Normalize(float noise) => (noise + 1f) / 2f;
}
