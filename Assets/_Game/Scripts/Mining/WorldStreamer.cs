using System.Collections.Generic;
using System.Threading.Tasks;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Mining
{
    public class WorldStreamer : MonoBehaviour
    {
        private Tilemap world;
        private Transform drill;
        private Planet planet;
        private MiningDef settings;
        private int chunkSize;

        private readonly Queue<BoundsInt> loadedChunks = new();
        private readonly HashSet<Vector2Int> generatedChunks = new();
        private Vector2Int lastDrillChunk = new(int.MinValue, int.MinValue);

        public void Init(Tilemap world, Transform drill, Planet planet, MiningDef settings)
        {
            this.world = world;
            this.drill = drill;
            this.planet = planet;
            this.settings = settings;

            int width = 6 * settings.ChunkTileRadius;
            width += width % 6;
            chunkSize = width / 3;

            world.ClearAllTiles();
            generatedChunks.Clear();
            loadedChunks.Clear();

            var initial = new List<Vector2Int>();
            int reach = settings.InitialChunkDistance;
            for (int x = -reach / 2; x < reach / 2; x++)
                for (int y = 0; y > -reach; y--)
                    if (generatedChunks.Add(new Vector2Int(x, y)))
                        initial.Add(new Vector2Int(x, y));
            LoadChunks(initial);
        }

        private void Update()
        {
            if (!drill) return;

            Vector3 position = drill.position;
            var drillChunk = new Vector2Int(Mathf.FloorToInt(position.x / chunkSize), Mathf.FloorToInt(position.y / chunkSize));
            if (drillChunk != lastDrillChunk)
            {
                lastDrillChunk = drillChunk;
                LoadChunksAround(drillChunk);
            }

            PlanetBattle? next = RunState.Current.NextBattle;
            if (next != null && position.y < next.Value.Depth - settings.BattleTriggerMargin)
            {
                Destroy(drill.gameObject);
                SceneFlow.Load(GameScene.Battle);
            }
        }

        private void LoadChunksAround(Vector2Int center)
        {
            var wanted = new List<Vector2Int>();
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 0; dy++)
                    if (generatedChunks.Add(new Vector2Int(center.x + dx, center.y + dy)))
                        wanted.Add(new Vector2Int(center.x + dx, center.y + dy));
            LoadChunks(wanted);
        }

        private void LoadChunks(List<Vector2Int> chunkCoords)
        {
            while (loadedChunks.Count > settings.KeepChunks)
            {
                BoundsInt old = loadedChunks.Dequeue();
                world.SetTilesBlock(old, new TileBase[old.size.x * old.size.y]);
            }

            if (chunkCoords.Count == 0) return;

            // Noise sampling is the expensive part and touches no engine state, so it runs in parallel;
            // the tilemap writes stay on the main thread.
            var chunks = new Chunk[chunkCoords.Count];
            Parallel.For(0, chunkCoords.Count, i => chunks[i] = ChunkGenerator.Generate(planet, chunkCoords[i], chunkSize));

            foreach (var chunk in chunks)
            {
                world.SetTilesBlock(chunk.Bounds, chunk.Tiles);
                loadedChunks.Enqueue(chunk.Bounds);
            }
        }
    }
}
