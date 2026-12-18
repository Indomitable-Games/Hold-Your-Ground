using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Battle;

public class CaveLayout
{
    public Vector3Int[] Positions { get; }
    public TileBase[] Tiles { get; }
    // Cave center Y per column; index 0 is the leftmost column (x = -width/2).
    public int[] CenterHeights { get; }
    // Topmost solid floor tile per column, indexed like CenterHeights.
    public int[] FloorHeights { get; }
    public int HalfWidth { get; }

    public CaveLayout(Vector3Int[] positions, TileBase[] tiles, int[] centerHeights, int[] floorHeights, int halfWidth)
    {
        Positions = positions;
        Tiles = tiles;
        CenterHeights = centerHeights;
        FloorHeights = floorHeights;
        HalfWidth = halfWidth;
    }

    public int CenterAt(float worldX) => CenterHeights[ColumnAt(worldX)];

    public int FloorAt(float worldX) => FloorHeights[ColumnAt(worldX)];

    private int ColumnAt(float worldX) => Mathf.Clamp(Mathf.FloorToInt(worldX) + HalfWidth, 0, CenterHeights.Length - 1);
}
