using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class ItemContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Items")]
    public static void Generate()
    {
        var items = new List<ItemDef>
        {
            new()
            {
                Id = "stone_drill", Name = "Stone Drill", Description = "Basic mining drill for extracting ores.",
                Cost = new() { { "stone", 20 }, { "iron", 10 } }, Size = new() { Width = 2, Height = 2 },
                Faction = "engineers", Research = "drill_tech_1",
            },
            new()
            {
                Id = "coal_generator", Name = "Coal Generator", Description = "Generates electricity from coal.",
                Cost = new() { { "coal", 15 }, { "iron", 25 } }, Size = new() { Width = 3, Height = 2 },
                Faction = "engineers", Research = "power_tech_1",
            },
            new()
            {
                Id = "barracks", Name = "Barracks", Description = "Trains and houses crew.",
                Cost = new() { { "stone", 30 }, { "iron", 20 } }, Size = new() { Width = 4, Height = 3 },
                Faction = "military", Research = "barracks_tech",
            },
        };
        ContentWriter.Write("Items", "items", items);
    }
}
