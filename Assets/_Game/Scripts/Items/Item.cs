using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using UnityEngine;

namespace HoldYourGround.Items;

public class Item
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public Faction Faction { get; }
    public string Research { get; }
    public Vector2Int Size { get; }
    public IReadOnlyDictionary<string, int> Cost { get; }
    public IReadOnlyList<IItemBehaviour> Behaviours { get; }

    public Item(ItemDef def, Faction faction, IReadOnlyList<IItemBehaviour> behaviours)
    {
        Id = def.Id;
        Name = def.Name;
        Description = def.Description;
        Faction = faction;
        Research = def.Research;
        Size = new Vector2Int(def.Size.Width, def.Size.Height);
        Cost = def.Cost;
        Behaviours = behaviours;
    }

    public bool ActsIn(GamePhase phase)
    {
        foreach (var behaviour in Behaviours)
            if ((behaviour.Phases & phase) != 0)
                return true;
        return false;
    }
}
