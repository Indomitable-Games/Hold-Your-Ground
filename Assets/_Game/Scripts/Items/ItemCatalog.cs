using System.Collections.Generic;
using System.Linq;
using HoldYourGround.Content;
using UnityEngine;

namespace HoldYourGround.Items;

public static class ItemCatalog
{
    public static bool IsBuilt { get; private set; }
    public static IReadOnlyDictionary<string, Item> Items { get; private set; }

    public static void Build()
    {
        if (IsBuilt)
            return;

        var items = new Dictionary<string, Item>();
        foreach (var def in ContentDatabase.Items.Values)
        {
            var behaviours = new List<IItemBehaviour>();
            foreach (var behaviourDef in def.Behaviours)
            {
                if (ItemBehaviourRegistry.TryCreate(behaviourDef, out var behaviour))
                    behaviours.Add(behaviour);
                else
                    Debug.LogError($"item '{def.Id}': behaviour type '{behaviourDef.Type}' is not registered");
            }
            items[def.Id] = new Item(def, ContentDatabase.Factions[def.Faction], behaviours);
        }

        Items = items;
        IsBuilt = true;
    }

    public static IEnumerable<Item> ForFaction(string factionId) => Items.Values.Where(i => i.Faction.Id == factionId);
}
