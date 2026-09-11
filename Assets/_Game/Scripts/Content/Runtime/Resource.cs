using System.Collections.Generic;
using HoldYourGround.Content.Defs;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Content.Runtime;

public class Resource
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public float Toughness { get; }
    public bool IsBase { get; }
    public float MainTileChance { get; }
    public IReadOnlyList<Tile> Tiles { get; }

    public Resource(ResourceDef def, IReadOnlyList<Tile> tiles)
    {
        Id = def.Id;
        Name = def.Name;
        Description = def.Description;
        Toughness = def.Toughness;
        IsBase = def.IsBase;
        MainTileChance = def.MainTileChance;
        Tiles = tiles;
    }

    public Resource WithTiles(IReadOnlyList<Tile> tiles) => new(this, tiles);

    private Resource(Resource other, IReadOnlyList<Tile> tiles)
    {
        Id = other.Id;
        Name = other.Name;
        Description = other.Description;
        Toughness = other.Toughness;
        IsBase = other.IsBase;
        MainTileChance = other.MainTileChance;
        Tiles = tiles;
    }
}
