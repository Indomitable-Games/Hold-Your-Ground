using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HoldYourGround.Content.Defs;
using HoldYourGround.Content.Runtime;
using Newtonsoft.Json;
using UnityEngine;

namespace HoldYourGround.Content;

/// <summary>
/// Everything loaded from JSON, immutable after Load(). Base content comes from Resources/Content/&lt;Folder&gt;,
/// then any StreamingAssets/Mods/&lt;mod&gt;/&lt;Folder&gt;/*.json overrides entries with the same id.
/// </summary>
public static class ContentDatabase
{
    private const string ResourcesRoot = "Content";
    private static readonly string ModsRoot = Path.Combine(Application.streamingAssetsPath, "Mods");

    public static bool IsLoaded { get; private set; }

    public static IReadOnlyDictionary<string, Resource> Resources { get; private set; }
    public static IReadOnlyDictionary<string, Planet> Planets { get; private set; }
    public static IReadOnlyList<Planet> PlanetsInOrder { get; private set; }
    public static IReadOnlyDictionary<string, Faction> Factions { get; private set; }
    public static IReadOnlyDictionary<string, ItemDef> Items { get; private set; }
    public static IReadOnlyDictionary<string, EnemyDef> Enemies { get; private set; }
    public static IReadOnlyDictionary<string, BattleDef> Battles { get; private set; }
    public static GameSettingsDef Settings { get; private set; }
    public static IReadOnlyDictionary<string, string> TileNameToResourceId { get; private set; }

    public static void Load()
    {
        if (IsLoaded)
            return;

        var errors = new List<string>();

        var resourceDefs = LoadDefs<ResourceDef>("Resources", d => d.Id, errors);
        var planetDefs = LoadDefs<PlanetDef>("Planets", d => d.Id, errors);
        var factionDefs = LoadDefs<FactionDef>("Factions", d => d.Id, errors);
        var itemDefs = LoadDefs<ItemDef>("Items", d => d.Id, errors);
        var enemyDefs = LoadDefs<EnemyDef>("Enemies", d => d.Id, errors);
        var battleDefs = LoadDefs<BattleDef>("Battles", d => d.Id, errors);
        Settings = LoadSingle<GameSettingsDef>("Settings", errors) ?? new GameSettingsDef();

        #region Cross-reference validation
        foreach (var item in itemDefs.Values)
        {
            if (!factionDefs.ContainsKey(item.Faction))
                errors.Add($"item '{item.Id}': faction '{item.Faction}' does not exist");
            if (item.Size.Width < 1 || item.Size.Height < 1)
                errors.Add($"item '{item.Id}': size must be at least 1x1");
        }
        foreach (var planet in planetDefs.Values)
        {
            if (!resourceDefs.TryGetValue(planet.BaseRock, out var baseRock))
                errors.Add($"planet '{planet.Id}': baseRock '{planet.BaseRock}' does not exist");
            else if (!baseRock.IsBase)
                errors.Add($"planet '{planet.Id}': baseRock '{planet.BaseRock}' is not marked isBase");
            foreach (var ore in planet.Ores)
                if (!resourceDefs.ContainsKey(ore.Resource))
                    errors.Add($"planet '{planet.Id}': ore resource '{ore.Resource}' does not exist");
            foreach (var battle in planet.Battles)
                if (!battleDefs.ContainsKey(battle.Battle))
                    errors.Add($"planet '{planet.Id}': battle '{battle.Battle}' does not exist");
            if (planet.VeinHeight <= 0f || planet.VeinHeight >= 1f)
                errors.Add($"planet '{planet.Id}': veinHeight must be between 0 and 1 exclusive");
        }
        foreach (var battle in battleDefs.Values)
            foreach (var wave in battle.Waves)
                if (!enemyDefs.ContainsKey(wave.Enemy))
                    errors.Add($"battle '{battle.Id}': wave enemy '{wave.Enemy}' does not exist");
        #endregion

        #region Build runtime objects
        var tileNameToResource = new Dictionary<string, string>();
        var resources = new Dictionary<string, Resource>();
        foreach (var def in resourceDefs.Values)
        {
            var tiles = TileFactory.LoadTiles(def.Tiles, errors, $"resource '{def.Id}'");
            resources[def.Id] = new Resource(def, tiles);
            foreach (var tile in tiles)
                tileNameToResource[tile.name] = def.Id;
        }

        var planets = new Dictionary<string, Planet>();
        var planetsInOrder = new List<Planet>();
        if (errors.Count == 0)
        {
            foreach (var def in planetDefs.Values)
            {
                var baseRock = resources[def.BaseRock];
                var ores = def.Ores
                    .Select(o => new Ore(TileFactory.BakeOreOntoRock(resources[o.Resource], baseRock), o.SpawnChance))
                    .ToList();
                var battles = def.Battles
                    .Select(b => new PlanetBattle(b.Depth, battleDefs[b.Battle]))
                    .ToList();
                var planet = new Planet(def, baseRock, ores, battles);
                planets[def.Id] = planet;
                planetsInOrder.Add(planet);
            }
        }
        #endregion

        if (errors.Count > 0)
        {
            foreach (var error in errors)
                Debug.LogError($"Content: {error}");
            throw new InvalidOperationException($"Content failed to load with {errors.Count} error(s); see log");
        }

        Resources = resources;
        Planets = planets;
        PlanetsInOrder = planetsInOrder;
        Factions = factionDefs.Values.ToDictionary(f => f.Id, f => new Faction(f));
        Items = itemDefs;
        Enemies = enemyDefs;
        Battles = battleDefs;
        TileNameToResourceId = tileNameToResource;
        IsLoaded = true;
    }

    #region JSON loading
    private static Dictionary<string, T> LoadDefs<T>(string folder, Func<T, string> idOf, List<string> errors)
    {
        var byId = new Dictionary<string, T>();
        foreach (var (source, json) in ReadAllJson(folder))
        {
            List<T> defs;
            try
            {
                defs = JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
            }
            catch (JsonException ex)
            {
                errors.Add($"{source}: {ex.Message}");
                continue;
            }

            foreach (var def in defs)
            {
                var id = idOf(def);
                if (string.IsNullOrWhiteSpace(id))
                    errors.Add($"{source}: an entry has no id");
                else
                    byId[id] = def;
            }
        }
        return byId;
    }

    private static T LoadSingle<T>(string folder, List<string> errors) where T : class
    {
        T result = null;
        foreach (var (source, json) in ReadAllJson(folder))
        {
            try
            {
                var loaded = JsonConvert.DeserializeObject<T>(json);
                if (loaded != null)
                    result = loaded;
            }
            catch (JsonException ex)
            {
                errors.Add($"{source}: {ex.Message}");
            }
        }
        return result;
    }

    private static IEnumerable<(string source, string json)> ReadAllJson(string folder)
    {
        foreach (var asset in UnityEngine.Resources.LoadAll<TextAsset>($"{ResourcesRoot}/{folder}"))
            yield return ($"Resources/{ResourcesRoot}/{folder}/{asset.name}.json", asset.text);

        if (!Directory.Exists(ModsRoot))
            yield break;

        foreach (var modDir in Directory.GetDirectories(ModsRoot).OrderBy(d => d))
        {
            var folderPath = Path.Combine(modDir, folder);
            if (!Directory.Exists(folderPath))
                continue;
            foreach (var file in Directory.GetFiles(folderPath, "*.json").OrderBy(f => f))
                yield return ($"Mods/{Path.GetFileName(modDir)}/{folder}/{Path.GetFileName(file)}", File.ReadAllText(file));
        }
    }
    #endregion
}
