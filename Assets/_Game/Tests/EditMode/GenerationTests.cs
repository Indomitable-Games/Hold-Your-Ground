using System.Linq;
using HoldYourGround.Battle;
using HoldYourGround.Content;
using HoldYourGround.Content.Defs;
using HoldYourGround.Mining;
using NUnit.Framework;
using UnityEngine;

namespace HoldYourGround.Tests.EditMode;

public class GenerationTests
{
    [OneTimeSetUp]
    public void LoadContent() => ContentDatabase.Load();

    [Test]
    public void CaveGenerationIsDeterministicForASeed()
    {
        var planet = ContentDatabase.PlanetsInOrder[0];
        var cave = new CaveGenDef { Width = 64, Height = 40, Octaves = 8 };

        var a = CaveGenerator.Generate(planet, cave, seed: 1234);
        var b = CaveGenerator.Generate(planet, cave, seed: 1234);
        var c = CaveGenerator.Generate(planet, cave, seed: 4321);

        Assert.That(a.CenterHeights, Is.EqualTo(b.CenterHeights));
        Assert.That(a.Positions, Is.EqualTo(b.Positions));
        Assert.That(a.CenterHeights, Is.Not.EqualTo(c.CenterHeights));
    }

    [Test]
    public void CaveLeavesAnAirGapInEveryColumn()
    {
        var planet = ContentDatabase.PlanetsInOrder[0];
        var cave = new CaveGenDef { Width = 64, Height = 60, CaveHeight = 15, Octaves = 8 };
        var layout = CaveGenerator.Generate(planet, cave, seed: 7);

        var filledPerColumn = layout.Positions.GroupBy(p => p.x).ToDictionary(g => g.Key, g => g.Count());
        int columnHeight = cave.Height - 1;
        foreach (var (x, filled) in filledPerColumn)
            Assert.That(filled, Is.LessThan(columnHeight), $"column {x} is completely solid");
    }

    [Test]
    public void SpawnAreaIsCenteredAndCarvesRamps()
    {
        var planet = ContentDatabase.PlanetsInOrder[0];
        var cave = new CaveGenDef { Width = 64, Height = 60, Octaves = 8 };
        var area = new SpawnAreaDef { FloorWidth = 10, RampLength = 3, ClearHeight = 2 };
        var layout = CaveGenerator.Generate(planet, cave, seed: 7);

        var (cells, spawn) = CaveGenerator.CarveSpawnArea(layout, cave, area);

        Assert.That(spawn.x, Is.EqualTo(0));
        Assert.That(cells.Min(c => c.x), Is.LessThanOrEqualTo(-area.FloorWidth / 2 - area.RampLength));
        Assert.That(cells.Max(c => c.x), Is.GreaterThanOrEqualTo(area.FloorWidth / 2 + area.RampLength));
    }

    [Test]
    public void EveryShippedCaveCanBeWalkedToTheShip([NUnit.Framework.Range(0, 59)] int seed)
    {
        var planet = ContentDatabase.PlanetsInOrder[0];
        foreach (var battle in ContentDatabase.Battles.Values)
        {
            var layout = CaveGenerator.Generate(planet, battle.Cave, seed);
            var (carved, _) = CaveGenerator.CarveSpawnArea(layout, battle.Cave, battle.SpawnArea);
            var solid = layout.Positions.Except(carved).ToHashSet();

            int reach = battle.Waves.Max(w => w.MaxDistance);
            int previous = FloorBelowCenter(-reach);
            for (int x = -reach + 1; x <= reach; x++)
            {
                int floor = FloorBelowCenter(x);
                int climb = x <= 0 ? floor - previous : previous - floor;
                Assert.That(climb, Is.LessThanOrEqualTo(1), $"'{battle.Id}' column {x} is a wall on the way to the ship");
                previous = floor;
            }

            int FloorBelowCenter(int x)
            {
                int y = layout.CenterAt(x);
                while (!solid.Contains(new Vector3Int(x, y, 0))) y--;
                return y;
            }
        }
    }

    [Test]
    public void ChunkCoversItsBoundsWithTiles()
    {
        var planet = ContentDatabase.PlanetsInOrder[0];
        Chunk chunk = ChunkGenerator.Generate(planet, new Vector2Int(2, -3), chunkSize: 16);

        Assert.That(chunk.Bounds.size.x * chunk.Bounds.size.y, Is.EqualTo(chunk.Tiles.Length));
        Assert.That(chunk.Tiles.All(t => t != null));
    }
}
