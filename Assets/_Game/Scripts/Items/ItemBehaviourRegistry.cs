using System;
using System.Collections.Generic;
using HoldYourGround.Content.Defs;

namespace HoldYourGround.Items;

/// <summary>
/// TODO: no behaviours are registered yet. Each concrete behaviour goes in Items/Behaviours/, implements
/// IItemBehaviour, and is registered here from GameBootstrap with the JSON "type" key it answers to, e.g.
/// Register("fuelTank", def => new FuelTankBehaviour(def)). The item's JSON "behaviours" entries carry their
/// own settings via ItemBehaviourDef.Settings, so a behaviour constructor reads what it needs from there.
/// </summary>
public static class ItemBehaviourRegistry
{
    private static readonly Dictionary<string, Func<ItemBehaviourDef, IItemBehaviour>> factories = new(StringComparer.OrdinalIgnoreCase);

    public static void Register(string type, Func<ItemBehaviourDef, IItemBehaviour> factory) => factories[type] = factory;

    public static bool TryCreate(ItemBehaviourDef def, out IItemBehaviour behaviour)
    {
        if (factories.TryGetValue(def.Type ?? "", out var factory))
        {
            behaviour = factory(def);
            return true;
        }
        behaviour = null;
        return false;
    }
}
