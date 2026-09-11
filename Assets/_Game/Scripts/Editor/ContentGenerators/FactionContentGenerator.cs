using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEditor;

namespace HoldYourGround.Editor.ContentGenerators;

public static class FactionContentGenerator
{
    [MenuItem("Hold Your Ground/Content/Generate Factions")]
    public static void Generate()
    {
        var factions = new List<FactionDef>
        {
            new()
            {
                Id = "engineers",
                Name = "Engineers",
                Description = "Drills, generators and everything that keeps the ship running.",
                Icon = "icon_engineers",
                Research = new()
                {
                    new() { Id = "drill_tech_1", Name = "Deep Mining", Description = "Unlock advanced mining tech.", Cost = new() { { "iron", 100 }, { "gold", 50 } }, Children = new() { "power_tech_1" } },
                    new() { Id = "power_tech_1", Name = "Power Systems", Description = "Generate electricity on board.", Cost = new() { { "iron", 150 }, { "coal", 75 } }, Parents = new() { "drill_tech_1" } },
                },
            },
            new()
            {
                Id = "military",
                Name = "Military",
                Description = "Defenses and the crew that mans them.",
                Icon = "icon_military",
                Research = new()
                {
                    new() { Id = "barracks_tech", Name = "Barracks", Description = "House and train crew.", Cost = new() { { "stone", 100 } } },
                },
            },
        };
        ContentWriter.Write("Factions", "factions", factions);
    }
}
