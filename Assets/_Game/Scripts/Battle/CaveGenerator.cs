using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Battle;

public static class CaveGenerator
{
    public static CaveLayout Generate(Planet planet, CaveGenDef cave, int seed)
    {
        var rng = new System.Random(seed);

        float[] frequencies = new float[cave.Octaves];
        float[] amplitudes = new float[cave.Octaves];
        float[] phases = new float[cave.Octaves];
        float[] periods = new float[cave.Octaves];
        for (int i = 0; i < cave.Octaves; i++)
        {
            float smoothBias = Mathf.Pow((float)rng.NextDouble(), 2f);
            frequencies[i] = Mathf.Lerp(cave.MinFrequency, cave.MaxFrequency, smoothBias);
            amplitudes[i] = Mathf.Lerp(cave.MinAmplitude, cave.MaxAmplitude, (float)rng.NextDouble());
            phases[i] = (float)rng.NextDouble() * Mathf.PI * 2f;
            periods[i] = Mathf.Lerp(0.01f, cave.Period, (float)rng.NextDouble());
        }

        var positions = new List<Vector3Int>();
        var tiles = new List<TileBase>();
        var centers = new List<int>();
        var floors = new List<int>();
        int halfWidth = cave.Width / 2;
        int halfCave = cave.CaveHeight / 2;
        int floorBumpRemaining = 0;

        for (int x = -halfWidth; x < halfWidth - 1; x++)
        {
            float center = 0f;
            for (int i = 0; i < cave.Octaves; i++)
                center += Mathf.Sin(x * periods[i] * frequencies[i] + phases[i]) * amplitudes[i];
            centers.Add((int)center);

            int ceilingJitter = rng.Next(-1, 1);
            if (x % 4 == 0 && rng.Next(0, 3) == 0)
                floorBumpRemaining = rng.Next(4, 7);
            int floorJitter = 0;
            if (floorBumpRemaining > 0)
            {
                floorJitter = -1;
                floorBumpRemaining--;
            }

            int top = Mathf.RoundToInt(center + halfCave + ceilingJitter);
            int bottom = Mathf.RoundToInt(center - halfCave - floorJitter);
            // Walkers hop one tile; a taller step strands them.
            if (floors.Count > 0)
                bottom = Mathf.Clamp(bottom, floors[^1] - 1, floors[^1] + 1);
            floors.Add(bottom);

            for (int y = -cave.Height / 2; y < cave.Height / 2 - 1; y++)
            {
                if (y > bottom && y < top) continue;
                positions.Add(new Vector3Int(x, y, 0));
                tiles.Add(planet.GetTile(x, y));
            }
        }

        return new CaveLayout(positions.ToArray(), tiles.ToArray(), centers.ToArray(), floors.ToArray(), halfWidth);
    }

    /// <summary>
    /// Cells to clear for a flat floor under the ship with ramps sloping up on each side until they meet the cave floor.
    /// Returns the cells and the spawn point above the floor's center.
    /// </summary>
    public static (List<Vector3Int> cells, Vector3Int spawn) CarveSpawnArea(CaveLayout layout, CaveGenDef cave, SpawnAreaDef area)
    {
        int floorY = layout.CenterAt(0f) - cave.CaveHeight / 2 - 1;
        int halfFloor = area.FloorWidth / 2;
        var cells = new List<Vector3Int>();

        void ClearColumn(int x, int y)
        {
            // Up to the cave's center at least, or a cave that climbs away from the ship leaves it sealed in a pocket.
            int top = Mathf.Max(y + area.ClearHeight, layout.CenterAt(x));
            for (; y <= top; y++)
                cells.Add(new Vector3Int(x, y, 0));
        }

        void CarveRamp(int direction)
        {
            for (int i = 1; i <= area.RampLength || layout.FloorAt(direction * (halfFloor + i)) >= floorY + i; i++)
                ClearColumn(direction * (halfFloor + i), floorY + i);
        }

        for (int x = -halfFloor; x <= halfFloor; x++)
            ClearColumn(x, floorY);
        CarveRamp(-1);
        CarveRamp(1);

        return (cells, new Vector3Int(0, floorY + 4, 0));
    }
}
