using System.Collections.Generic;
using System.Threading.Tasks;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining;

public class WorldStreamer : MonoBehaviour
{
    private Tilemap world;
    private Transform drill;
    private Planet planet;
    private MiningDef settings;
    private int chunkSize;
    private TileBase[] emptyChunk;

    #region Chunk bookkeeping
    private readonly Queue<(Vector2Int coord, BoundsInt bounds)> loadedChunks = new();
    private readonly HashSet<Vector2Int> loadedCoords = new();
    private readonly List<(Vector2Int coord, Task<Chunk> task)> pendingChunks = new();
    private Vector2Int lastDrillChunk = new(int.MinValue, int.MinValue);
    #endregion

    public void Init(Tilemap world, Transform drill, Planet planet, MiningDef settings)
    {
        this.world = world;
        this.drill = drill;
        this.planet = planet;
        this.settings = settings;

        chunkSize = 2 * settings.ChunkTileRadius;
        if (chunkSize <= 0)
        {
            Debug.LogError($"{name}: mining chunkTileRadius must be positive, found {settings.ChunkTileRadius}");
            enabled = false;
            return;
        }
        emptyChunk = new TileBase[chunkSize * chunkSize];

        world.ClearAllTiles();
        loadedCoords.Clear();
        loadedChunks.Clear();
        pendingChunks.Clear();

        // Generated synchronously so the drill never starts in empty space.
        var initial = new List<Vector2Int>();
        int reach = settings.InitialChunkDistance;
        for (int x = -reach / 2; x <= reach / 2; x++)
            for (int y = 0; y > -reach; y--)
                if (loadedCoords.Add(new Vector2Int(x, y)))
                    initial.Add(new Vector2Int(x, y));

        var chunks = new Chunk[initial.Count];
        Parallel.For(0, initial.Count, i => chunks[i] = ChunkGenerator.Generate(planet, initial[i], chunkSize));
        for (int i = 0; i < chunks.Length; i++)
        {
            world.SetTilesBlock(chunks[i].Bounds, chunks[i].Tiles);
            loadedChunks.Enqueue((initial[i], chunks[i].Bounds));
        }
    }

    private void Update()
    {
        if (!drill) return;

        // One finished chunk per frame, so a chunk crossing spreads its tilemap writes instead of spiking one frame.
        for (int i = 0; i < pendingChunks.Count; i++)
        {
            var (coord, task) = pendingChunks[i];
            if (!task.IsCompleted) continue;

            pendingChunks.RemoveAt(i);
            if (task.IsFaulted)
            {
                Debug.LogError($"{name}: generating chunk {coord} failed: {task.Exception}");
                loadedCoords.Remove(coord);
                break;
            }
            world.SetTilesBlock(task.Result.Bounds, task.Result.Tiles);
            loadedChunks.Enqueue((coord, task.Result.Bounds));
            break;
        }

        Vector3 position = drill.position;
        // Chunk x is centred on x * chunkSize (see ChunkGenerator), so shift by half a chunk before flooring.
        var drillChunk = new Vector2Int(
            Mathf.FloorToInt((position.x + chunkSize / 2) / chunkSize),
            Mathf.FloorToInt(position.y / chunkSize));
        if (drillChunk != lastDrillChunk)
        {
            lastDrillChunk = drillChunk;
            UnloadChunksBeyond(drillChunk);
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 0; dy++)
                {
                    var coord = new Vector2Int(drillChunk.x + dx, drillChunk.y + dy);
                    if (loadedCoords.Add(coord))
                        pendingChunks.Add((coord, Task.Run(() => ChunkGenerator.Generate(planet, coord, chunkSize))));
                }
        }

        PlanetBattle? next = RunState.Current.NextBattle;
        if (next != null && position.y < next.Value.Depth - settings.BattleTriggerMargin)
        {
            Destroy(drill.gameObject);
            drill = null;
            SceneFlow.Load(GameScene.Battle);
        }
    }

    private void UnloadChunksBeyond(Vector2Int center)
    {
        for (int i = loadedChunks.Count; i > 0 && loadedChunks.Count > settings.KeepChunks; i--)
        {
            var chunk = loadedChunks.Dequeue();
            if (Mathf.Abs(chunk.coord.x - center.x) <= 1 && Mathf.Abs(chunk.coord.y - center.y) <= 1)
            {
                loadedChunks.Enqueue(chunk);
                continue;
            }
            world.SetTilesBlock(chunk.bounds, emptyChunk);
            loadedCoords.Remove(chunk.coord);
        }
    }
}
