using Assets.Scripts;

using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class BattleSettings
{
    public List<EnemySpawnSettings> enemies;
    public BattleGenSettings battleGenSettings;
}

[System.Serializable]
public class BattleGenSettings
{
    public int width;
    public int height;
    public int octaves;
    public float minFreq;
    public float maxFreq;
    public int minAmp;
    public int maxAmp;
    public float period;
    public int caveHeight;
}

[System.Serializable]
public class EnemySpawnSettings
{
    public GameObject enemy;
    public int spawnMin;
    public int spawnMax;
    public int spawnCount;
}


public class BattleGen : MonoBehaviour
{
    private GameObject _player;
    private Tilemap _world;
    private List<EnemySpawnSettings> _enemies;

    private static System.Random rand;
    public List<int> Init(Tilemap world, GameObject player, BattleSettings settings)
    {
        _world = world;
        _player = player;
        _enemies = settings.enemies; 
        var x = GenerateCaveChunk(settings.battleGenSettings);
        rand = new System.Random();
        SpawnEnemies();

        return x;
    }

    public List<int> GenerateCaveChunk(BattleGenSettings settings)
    {
        var rng = new System.Random(Globals.PlanetList[Globals.planetID].Seed + Globals.PlanetList[Globals.planetID].battleIndex);

        // Generate sine wave parameters
        float[] freqs = new float[settings.octaves];
        float[] amps = new float[settings.octaves];
        float[] phases = new float[settings.octaves];
        float[] periods = new float[settings.octaves];

        for (int i = 0; i < settings.octaves; i++)
        {
            float t = Mathf.Pow((float)rng.NextDouble(), 2f); // bias toward smoother
            freqs[i] = Mathf.Lerp(settings.minFreq, settings.maxFreq, t);
            amps[i] = Mathf.Lerp(settings.minAmp, settings.maxAmp, (float)rng.NextDouble());
            phases[i] = (float)rng.NextDouble() * Mathf.PI * 2f;
            periods[i] = Mathf.Lerp(.01f, settings.period, (float)rng.NextDouble());
        }

        var tiles = new List<TileBase>();
        var vectors = new List<Vector3Int>();
        int bump = 0;
        List<int> centers = new();
        for (int x = -settings.width / 2; x < settings.width / 2 - 1; x++)
        {
            // Combined sine waves to get center Y
            float caveCenterY = 0f;
            for (int i = 0; i < settings.octaves; i++)
            {
                caveCenterY += Mathf.Sin((x * periods[i]) * freqs[i] + phases[i]) * amps[i];
            }
            centers.Add((int)caveCenterY);
            int halfHeight = settings.caveHeight / 2;

            // Asymmetrical variation
            int topVariance = rng.Next(-1, 1);
            int bottomVariance = 0;

            if (x % 4 == 0 && rng.Next(0, 3) == 0)
            {
                bump = rng.Next(4, 7);
            }
            if (bump > 0)
            {
                bottomVariance = -1;
                bump--;
            }

            int caveTop = Mathf.RoundToInt(caveCenterY + halfHeight + topVariance);
            int caveBottom = Mathf.RoundToInt(caveCenterY - halfHeight - bottomVariance);

            for (int y = -settings.height / 2; y < settings.height / 2 - 1; y++)
            {
                if (y > caveBottom && y < caveTop)
                {
                    // Inside the cave — air
                    continue;
                }

                // Outside the cave — solid
                var pos = new Vector3Int(x, y, 0);
                var tile = Globals.PlanetList[Globals.planetID]
                    .GetResource(new System.Drawing.Point(x, y));

                vectors.Add(pos);
                tiles.Add(tile);
            }
        }

        _world.SetTiles(vectors.ToArray(), tiles.ToArray());
        return centers;
    }

    void Start()
    {


    }

    public void SpawnEnemies()
    {
        GameObject EnemyContainer = new GameObject("Enemy Container");
        EnemyContainer.transform.parent = transform;
        //Instantiate(EnemyContainer, transform);
        foreach (var x in _enemies)
        {
            for (int i = 0; i < x.spawnCount; i++)
            {
                int tileOffset = rand.Next(x.spawnMin, x.spawnMax);
                int direction = (rand.Next(0, 2) == 0) ? -1 : 1; // Randomly choose left (-1) or right (1)

                Vector3 playerPosition = _player.transform.position;
                Vector3 spawnPosition = new Vector3(playerPosition.x + (tileOffset * direction), playerPosition.y, playerPosition.z);

                var enemy = Instantiate(x.enemy, spawnPosition, Quaternion.identity, EnemyContainer.transform);
                enemy.SetActive(false);
            }
        }
    }

}
