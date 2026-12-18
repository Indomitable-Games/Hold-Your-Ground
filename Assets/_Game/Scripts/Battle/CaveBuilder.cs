using System.Collections.Generic;
using HoldYourGround.Battle.Enemies;
using HoldYourGround.Content;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Battle;

public class CaveBuilder : MonoBehaviour
{
    private Tilemap world;
    private System.Random rng;

    public CaveLayout Build(Tilemap world, Planet planet, BattleDef battle, int seed)
    {
        this.world = world;
        rng = new System.Random(seed);

        CaveLayout layout = CaveGenerator.Generate(planet, battle.Cave, seed);
        world.SetTiles(layout.Positions, layout.Tiles);
        return layout;
    }

    public Vector3 CarveSpawnArea(CaveLayout layout, BattleDef battle)
    {
        var (cells, spawn) = CaveGenerator.CarveSpawnArea(layout, battle.Cave, battle.SpawnArea);
        // One batched write, so the tilemap collider rebuilds once instead of once per cell.
        world.SetTiles(cells.ToArray(), new TileBase[cells.Count]);
        return spawn + new Vector3(0.5f, 0.5f, 0f);
    }

    public void SpawnWaves(CaveLayout layout, BattleDef battle, Vector3 shipPosition, IReadOnlyDictionary<string, GameObject> enemyPrefabs)
    {
        var container = new GameObject("Enemies").transform;
        container.SetParent(transform, false);

        foreach (WaveDef wave in battle.Waves)
        {
            EnemyDef enemy = ContentDatabase.Enemies[wave.Enemy];
            if (!enemyPrefabs.TryGetValue(enemy.Prefab, out GameObject prefab))
            {
                Debug.LogError($"{name}: enemy '{enemy.Id}' wants prefab '{enemy.Prefab}' but the Battle scene has no prefab wired under that key");
                continue;
            }

            for (int i = 0; i < wave.Count; i++)
            {
                int distance = rng.Next(wave.MinDistance, wave.MaxDistance);
                int side = rng.Next(0, 2) == 0 ? -1 : 1;
                // The cave winds up and down, so the ship's height is inside rock this far out.
                float x = shipPosition.x + distance * side;
                var position = new Vector3(x, layout.CenterAt(x), shipPosition.z);

                var instance = Instantiate(prefab, position, Quaternion.identity, container);
                instance.GetComponent<Enemy>().Init(enemy);
            }
        }
    }
}
