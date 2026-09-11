using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Battle;

public class CaveLayout
{
    public Vector3Int[] Positions { get; }
    public TileBase[] Tiles { get; }
    /// <summary>Cave center Y for each column, index 0 = leftmost column (x = -width/2).</summary>
    public int[] CenterHeights { get; }
    public int HalfWidth { get; }

    public CaveLayout(Vector3Int[] positions, TileBase[] tiles, int[] centerHeights, int halfWidth)
    {
        Positions = positions;
        Tiles = tiles;
        CenterHeights = centerHeights;
        HalfWidth = halfWidth;
    }

    public int CenterAt(float worldX) => CenterHeights[Mathf.Clamp(Mathf.FloorToInt(worldX) + HalfWidth, 0, CenterHeights.Length - 1)];
}
