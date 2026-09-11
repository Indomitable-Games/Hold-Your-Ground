using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class ResourceContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Resources")]
    public static void Generate()
    {
        var resources = new List<ResourceDef>
        {
            new()
            {
                Id = "stone", Name = "Stone", Description = "Common rock.", Toughness = 1.2f, MainTileChance = 0.5f, IsBase = true,
                Tiles = new() { "Tile/TilePalette/BaseTiles/Base_Stone_14", "Tile/TilePalette/BaseTiles/Base_Stone_0", "Tile/TilePalette/BaseTiles/Base_Stone_7" },
            },
            Ore("coal", "Coal", 0.2f),
            Ore("copper", "Copper", 0.2f),
            Ore("diamond", "Diamond", 0.2f),
            Ore("gold", "Gold", 0.2f),
            Ore("iron", "Iron", 0.2f),
            Ore("lapis", "Lapis", 0.2f),
        };
        ContentWriter.Write("Resources", "resources", resources);
    }

    private static ResourceDef Ore(string id, string name, float toughness) => new()
    {
        Id = id, Name = name, Description = $"{name} ore.", Toughness = toughness, MainTileChance = 0.5f, IsBase = false,
        Tiles = new() { $"Tile/TilePalette/OreTiles/{name}-1", $"Tile/TilePalette/OreTiles/{name}-2" },
    };
}
