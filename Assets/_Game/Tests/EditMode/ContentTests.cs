using System.Linq;
using HoldYourGround.Content;
using HoldYourGround.Items;
using NUnit.Framework;

namespace HoldYourGround.Tests.EditMode;

public class ContentTests
{
    [OneTimeSetUp]
    public void LoadContent()
    {
        ContentDatabase.Load();
        ItemCatalog.Build();
    }

    [Test]
    public void ShippedContentLoadsWithoutErrors()
    {
        Assert.That(ContentDatabase.IsLoaded);
        Assert.That(ContentDatabase.Resources, Is.Not.Empty);
        Assert.That(ContentDatabase.PlanetsInOrder, Is.Not.Empty);
        Assert.That(ContentDatabase.Factions, Is.Not.Empty);
        Assert.That(ContentDatabase.Enemies, Is.Not.Empty);
        Assert.That(ContentDatabase.Battles, Is.Not.Empty);
    }

    [Test]
    public void EveryResourceHasAtLeastOneTile()
    {
        foreach (var resource in ContentDatabase.Resources.Values)
            Assert.That(resource.Tiles, Is.Not.Empty, $"resource '{resource.Id}' has no tiles");
    }

    [Test]
    public void BaseRockHasThreeVariants()
    {
        foreach (var planet in ContentDatabase.PlanetsInOrder)
            Assert.That(planet.BaseRock.Tiles.Count, Is.EqualTo(3), $"planet '{planet.Id}' base rock needs [main, rareA, rareB] tiles");
    }

    [Test]
    public void PlanetBattlesGetDeeperInOrder()
    {
        // WorldStreamer triggers battles sequentially, so an out-of-order depth would never be reached.
        foreach (var planet in ContentDatabase.PlanetsInOrder)
        {
            var depths = planet.Battles.Select(b => b.Depth).ToList();
            Assert.That(depths, Is.Ordered.Descending, $"planet '{planet.Id}' battle depths must descend");
            Assert.That(depths.All(d => d < 0), $"planet '{planet.Id}' battle depths must be below the surface");
        }
    }

    [Test]
    public void EveryItemBelongsToAKnownFaction()
    {
        foreach (var item in ItemCatalog.Items.Values)
            Assert.That(ContentDatabase.Factions.ContainsKey(item.Faction.Id), $"item '{item.Id}' faction '{item.Faction.Id}' missing");
    }

    [Test]
    public void EveryWaveEnemyHasAPrefabKey()
    {
        foreach (var battle in ContentDatabase.Battles.Values)
            foreach (var wave in battle.Waves)
                Assert.That(ContentDatabase.Enemies[wave.Enemy].Prefab, Is.Not.Empty, $"enemy '{wave.Enemy}' has no prefab key");
    }
}
