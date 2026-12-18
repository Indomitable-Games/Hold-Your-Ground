using System.Collections.Generic;
using HoldYourGround.Content;
using HoldYourGround.Content.Runtime;
using HoldYourGround.Shared.Utilities;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining;

public class TileMiner
{
    private readonly List<Resource> mined = new();
    // Null value: base rock or a tile with no resource. Tile.name allocates a string, so each tile asset is looked up once.
    private readonly Dictionary<TileBase, Resource> resourceByTile = new();

    /// <returns>The non-base resources in the tiles the drill outline crossed; those tiles are cleared. The list is reused by the next call.</returns>
    public IReadOnlyList<Resource> Mine(Tilemap tilemap, Vector2[] drillOutlineWorld)
    {
        mined.Clear();

        var bounds = new Bounds(drillOutlineWorld[0], Vector3.zero);
        for (int i = 1; i < drillOutlineWorld.Length; i++)
            bounds.Encapsulate(drillOutlineWorld[i]);
        bounds.Expand(0.1f);

        Vector3Int minCell = tilemap.WorldToCell(bounds.min);
        Vector3Int maxCell = tilemap.WorldToCell(bounds.max);
        Vector2 cellSize = tilemap.cellSize;

        for (int x = minCell.x; x <= maxCell.x; x++)
        {
            for (int y = minCell.y; y <= maxCell.y; y++)
            {
                var cell = new Vector3Int(x, y, 0);
                TileBase tile = tilemap.GetTile(cell);
                if (tile == null) continue;

                Vector3 center = tilemap.GetCellCenterWorld(cell);
                var rect = new Rect(center.x - cellSize.x / 2f, center.y - cellSize.y / 2f, cellSize.x, cellSize.y);
                if (!OutlineCrosses(drillOutlineWorld, rect)) continue;

                if (!resourceByTile.TryGetValue(tile, out Resource resource))
                {
                    resource = ContentDatabase.TileNameToResourceId.TryGetValue(tile.name, out string resourceId)
                        && ContentDatabase.Resources[resourceId] is { IsBase: false } ore
                        ? ore
                        : null;
                    resourceByTile[tile] = resource;
                }
                if (resource != null)
                    mined.Add(resource);
                tilemap.SetTile(cell, null);
            }
        }

        return mined;
    }

    private static bool OutlineCrosses(Vector2[] outline, Rect rect)
    {
        for (int i = 0; i < outline.Length - 1; i++)
            if (Geometry2D.SegmentIntersectsRect(outline[i], outline[i + 1], rect))
                return true;
        return false;
    }
}
