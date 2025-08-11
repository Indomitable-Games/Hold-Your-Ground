using Assets.Scripts;

using JetBrains.Annotations;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class GenWorld : MonoBehaviour
{
    [Header("World Settings")]
    public Tilemap world;
    public int chunkSize;

    private GameObject player;
    private readonly Queue<BoundsInt> last = new();
    private readonly HashSet<Vector2Int> generatedChunks = new();
    private Vector2Int lastPlayerChunk = new(-9999, -9999);

    public void Init(Tilemap T, GameObject p, int playerGenDistance, int GenDistance = 50)
    {
        player = p;
        world = T;

        int width = 6 * playerGenDistance;
        width += width % 6;
        chunkSize = width / 3;

        world.ClearAllTiles();

        var chunkOffsets = new List<Vector2Int>
        {
            Vector2Int.zero,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
            Vector2Int.down + Vector2Int.left,
            Vector2Int.down + Vector2Int.right
        };

        for (int i = -GenDistance/2; i < GenDistance/2; i++)
        {
            for (int j = 0; j > -GenDistance; j--)
            {
                chunkOffsets.Add(new Vector2Int(i,j));
            }
        }
        GenChunkHandlerFromCoords(chunkOffsets);
    }

    private void Start()
    {
    }

    private void Update()
    {
        if (!player) return;

        Vector3 playerPos = player.transform.position;
        var playerChunk = new Vector2Int(
            Mathf.FloorToInt(playerPos.x / chunkSize),
            Mathf.FloorToInt(playerPos.y / chunkSize)
        );

        if (playerChunk != lastPlayerChunk)
        {
            lastPlayerChunk = playerChunk;
            GenerateChunksAroundPlayer(playerChunk);
        }

        if (playerPos.y < Globals.PlanetList[Globals.planetID].GetBattleDepth() - 10)
            LoadBattle();
    }

    private void GenerateChunksAroundPlayer(Vector2Int centerChunk)
    {
        var chunksToGenerate = new List<Vector2Int>();
        const int radius = 1;

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= 0; dy++)
            {
                var chunkCoord = new Vector2Int(centerChunk.x + dx, centerChunk.y + dy);
                if (generatedChunks.Add(chunkCoord))
                {
                    chunksToGenerate.Add(chunkCoord);
                }
            }
        }

        if (chunksToGenerate.Count > 0)
            GenChunkHandlerFromCoords(chunksToGenerate);
    }

    private void LoadBattle()
    {
        if (player) Destroy(player);
        SceneManager.LoadScene("Battle");
    }

    private void GenChunkHandlerFromCoords(List<Vector2Int> chunkCoords)
    {
        var sw = Stopwatch.StartNew();

        // Prune old chunks
        while (last.Count > Globals.lastChunks)
        {
            var boundsToRemove = last.Dequeue();
            var emptyTiles = new TileBase[boundsToRemove.size.x * boundsToRemove.size.y];
            world.SetTilesBlock(boundsToRemove, emptyTiles);
        }

        if (chunkCoords.Count == 0) return;

        // Run generation on separate threads
        var chunkTasks = chunkCoords.Select(coord => Task.Run(() => GenerateChunkData(coord))).ToArray();

        // Wait for all to finish
        Task.WaitAll(chunkTasks);

        // Apply results on main thread
        foreach (var task in chunkTasks)
        {
            var result = task.Result;
            world.SetTilesBlock(result.bounds, result.tiles);
            last.Enqueue(result.bounds);
        }

        sw.Stop();
        UnityEngine.Debug.Log($"[GenChunkHandlerFromCoords] Total time: {sw.ElapsedMilliseconds} ms");
    }

    private (BoundsInt bounds, TileBase[] tiles) GenerateChunkData(Vector2Int chunkOffset)
    {
        var sw = Stopwatch.StartNew();

        int originX = chunkOffset.x * chunkSize;
        int originY = chunkOffset.y * chunkSize;
        var bounds = new BoundsInt(originX - chunkSize / 2, originY, 0, chunkSize, chunkSize, 1);

        var tiles = new TileBase[chunkSize * chunkSize];

        for (int y = 0; y < chunkSize; y++)
        {
            for (int x = 0; x < chunkSize; x++)
            {
                int tileIndex = y * chunkSize + x;
                int worldX = bounds.x + x;
                int worldY = bounds.y + y;

                tiles[tileIndex] = Globals.PlanetList[Globals.planetID]
                    .GetResource(new System.Drawing.Point(worldX, worldY));
            }
        }

        sw.Stop();
        UnityEngine.Debug.Log($"Chunk {chunkOffset} generated in {sw.ElapsedMilliseconds} ms");
        return (bounds, tiles);
    }
}
