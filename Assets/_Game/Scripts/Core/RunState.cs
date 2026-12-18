using System.Collections.Generic;
using HoldYourGround.Content;
using HoldYourGround.Content.Runtime;
using HoldYourGround.Items;

namespace HoldYourGround.Core;

public class RunState
{
    public static RunState Current { get; private set; }

    public Planet SelectedPlanet { get; set; }
    public ShipStats Ship { get; }
    public List<Item> Loadout { get; } = new();
    public Dictionary<Resource, int> MinedResources { get; } = new();
    public int BattleIndex { get; private set; }
    public float DepthReached { get; set; }

    private RunState()
    {
        SelectedPlanet = ContentDatabase.PlanetsInOrder[0];
        Ship = new ShipStats(ContentDatabase.Settings.Ship);
    }

    public static void StartNew() => Current = new RunState();

    public PlanetBattle? NextBattle =>
        BattleIndex < SelectedPlanet.Battles.Count ? SelectedPlanet.Battles[BattleIndex] : null;

    public void AdvanceBattle() => BattleIndex++;

    public void AddMined(Resource resource, int amount = 1)
    {
        MinedResources.TryGetValue(resource, out int current);
        MinedResources[resource] = current + amount;
    }
}
