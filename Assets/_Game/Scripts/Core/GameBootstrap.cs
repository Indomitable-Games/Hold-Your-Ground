using HoldYourGround.Content;
using HoldYourGround.Items;
using UnityEngine;

namespace HoldYourGround.Core;

public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void EnsureInitialized()
    {
        ContentDatabase.Load();
        ItemCatalog.Build();
        if (RunState.Current == null)
            RunState.StartNew();
    }
}
