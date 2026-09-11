using System;
using UnityEngine;

namespace HoldYourGround.Battle;

[Serializable]
public class EnemyPrefabEntry
{
    // Matches EnemyDef.prefab in the enemy JSON.
    public string key;
    public GameObject prefab;
}
