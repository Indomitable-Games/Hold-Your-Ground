using System.Collections.Generic;
using HoldYourGround.Content.Defs;

namespace HoldYourGround.Content.Runtime;

public class Faction
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Icon { get; }
    public IReadOnlyList<ResearchDef> Research { get; }

    public Faction(FactionDef def)
    {
        Id = def.Id;
        Name = def.Name;
        Description = def.Description;
        Icon = def.Icon;
        Research = def.Research;
    }
}
