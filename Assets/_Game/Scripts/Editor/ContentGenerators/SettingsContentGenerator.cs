using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class SettingsContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Settings")]
    public static void Generate()
    {
        var settings = new GameSettingsDef
        {
            Ship = new() { Speed = 10f, TurnRadius = 75f, TurnSpeed = 0.8f, Fuel = 5000, Sharpness = 100 },
            Mining = new() { ChunkTileRadius = 20, InitialChunkDistance = 5, KeepChunks = 25, BattleTriggerMargin = 10 },
            Miner = new() { WalkSpeed = 2f, RunSpeed = 4f, JumpForce = 5f, AttackRange = 30f },
            BattleCamera = new() { ZoomSpeed = 5f, MinZoom = 5f, MaxZoom = 20f, PanSpeed = 25f, SmoothTime = 0.2f, EdgePanPixels = 50f, MinX = -200f, MaxX = 200f },
        };
        ContentWriter.Write("Settings", "settings", settings);
    }
}
