using HoldYourGround.Content.Runtime;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining;

public static class ChunkGenerator
{
    public static Chunk Generate(Planet planet, Vector2Int chunkCoord, int chunkSize)
    {
        int originX = chunkCoord.x * chunkSize - chunkSize / 2;
        int originY = chunkCoord.y * chunkSize;
        var bounds = new BoundsInt(originX, originY, 0, chunkSize, chunkSize, 1);

        var tiles = new TileBase[chunkSize * chunkSize];
        for (int y = 0; y < chunkSize; y++)
            for (int x = 0; x < chunkSize; x++)
                tiles[y * chunkSize + x] = planet.GetTile(originX + x, originY + y);

        return new Chunk(bounds, tiles);
    }
}
