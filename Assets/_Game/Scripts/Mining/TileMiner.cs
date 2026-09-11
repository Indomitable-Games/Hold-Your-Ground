using System.Collections.Generic;
using HoldYourGround.Content;
using HoldYourGround.Content.Runtime;
using HoldYourGround.Shared.Utilities;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining;

public static class TileMiner
{
    /// <summary>
    /// Clears every tile the drill outline crosses and returns the non-base resources that were in them.
    /// </summary>
    public static List<Resource> Mine(Tilemap tilemap, Vector2[] drillOutlineWorld)
    {
        var mined = new List<Resource>();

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

                if (ContentDatabase.TileNameToResourceId.TryGetValue(tile.name, out string resourceId))
                {
                    var resource = ContentDatabase.Resources[resourceId];
                    if (!resource.IsBase)
                        mined.Add(resource);
                }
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
