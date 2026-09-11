using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining;

public readonly struct Chunk
{
    public BoundsInt Bounds { get; }
    public TileBase[] Tiles { get; }

    public Chunk(BoundsInt bounds, TileBase[] tiles)
    {
        Bounds = bounds;
        Tiles = tiles;
    }
}
