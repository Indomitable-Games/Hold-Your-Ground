using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Battle.RTS;

public static class BuildPlacement
{
    /// <summary>
    /// Walks down from the cave center at the pointer's column to the first solid tile and snaps a build spot to it.
    /// Building needs two adjacent exposed tiles; the spot centers on the pointer if both neighbours qualify,
    /// otherwise on the tile itself. Null when the column has no floor at all.
    /// </summary>
    public static Placement? FindGround(Tilemap tilemap, CaveLayout cave, int caveHeight, float worldX)
    {
        int centerY = cave.CenterAt(worldX);
        int baseX = Mathf.FloorToInt(worldX);
        float fraction = worldX - baseX;
        int nearSide = fraction < 0.5f ? baseX - 1 : baseX + 1;
        int farSide = fraction < 0.5f ? baseX + 1 : baseX - 1;

        for (int y = centerY; y >= centerY - caveHeight; y--)
        {
            var cell = new Vector3Int(baseX, y, 0);
            if (!tilemap.HasTile(cell)) continue;

            bool exposed = IsExposed(tilemap, cell);
            bool nearExposed = IsExposed(tilemap, new Vector3Int(nearSide, y, 0));
            bool farExposed = IsExposed(tilemap, new Vector3Int(farSide, y, 0));

            bool centerOnPointer = exposed && nearExposed;
            bool canBuild = centerOnPointer || (exposed && farExposed);
            // Top face of the floor tile; buildables pivot at their base.
            float groundY = y + 1f;
            var position = centerOnPointer ? new Vector3(worldX, groundY, 0f) : new Vector3(baseX + 0.5f, groundY, 0f);
            return new Placement(position, canBuild);
        }

        return null;
    }

    private static bool IsExposed(Tilemap tilemap, Vector3Int cell) => tilemap.HasTile(cell) && !tilemap.HasTile(cell + Vector3Int.up);

    /// <summary>
    /// Snaps to the nearest finished, empty mount within <paramref name="snapDistance"/> of the pointer.
    /// Falls back to an unbuildable spot at the pointer so the ghost still follows it.
    /// </summary>
    public static Placement FindMount(IReadOnlyList<Buildable> structures, Vector3 pointer, float snapDistance)
    {
        Buildable nearest = null;
        float nearestDistance = snapDistance;
        for (int i = 0; i < structures.Count; i++)
        {
            Buildable structure = structures[i];
            if (!structure.AcceptsMount) continue;
            float distance = Vector2.Distance(structure.MountPoint, pointer);
            if (distance >= nearestDistance) continue;
            nearest = structure;
            nearestDistance = distance;
        }

        return nearest != null
            ? new Placement(nearest.MountPoint, canBuild: true, nearest)
            : new Placement(new Vector3(pointer.x, pointer.y, 0f), canBuild: false);
    }
}
