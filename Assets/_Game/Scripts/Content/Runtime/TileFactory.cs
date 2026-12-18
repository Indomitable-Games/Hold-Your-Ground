using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace HoldYourGround.Content.Runtime;

public static class TileFactory
{
    private const int BakedSize = 256;

    public static List<Tile> LoadTiles(IEnumerable<string> resourcePaths, List<string> errors, string owner)
    {
        var tiles = new List<Tile>();
        foreach (var path in resourcePaths)
        {
            var tile = Resources.Load<Tile>(path);
            if (tile == null)
                errors.Add($"{owner}: tile '{path}' not found under Resources/");
            else
                tiles.Add(tile);
        }
        return tiles;
    }

    public static Resource BakeOreOntoRock(Resource ore, Resource baseRock)
    {
        var baked = new List<Tile>(ore.Tiles.Count);
        foreach (var oreTile in ore.Tiles)
        {
            var tile = Object.Instantiate(oreTile);
            tile.name = oreTile.name;
            tile.sprite = Composite(baseRock.Tiles[0].sprite, oreTile.sprite);
            baked.Add(tile);
        }
        return ore.WithTiles(baked);
    }

    private static Sprite Composite(Sprite background, Sprite overlay)
    {
        var combined = new Texture2D(BakedSize, BakedSize, TextureFormat.ARGB32, false);

        var backgroundRect = background.textureRect;
        combined.SetPixels(0, 0, (int)backgroundRect.width, (int)backgroundRect.height,
            background.texture.GetPixels((int)backgroundRect.x, (int)backgroundRect.y, (int)backgroundRect.width, (int)backgroundRect.height));

        var overlayRect = overlay.textureRect;
        int overlayWidth = (int)overlayRect.width;
        int overlayHeight = (int)overlayRect.height;
        var overlayPixels = overlay.texture.GetPixels((int)overlayRect.x, (int)overlayRect.y, overlayWidth, overlayHeight);
        int offsetX = (BakedSize - overlayWidth) / 2;
        int offsetY = (BakedSize - overlayHeight) / 2;

        Color[] combinedPixels = combined.GetPixels();
        for (int y = 0; y < overlayHeight; y++)
        {
            for (int x = 0; x < overlayWidth; x++)
            {
                int targetX = offsetX + x;
                int targetY = offsetY + y;
                if (targetX < 0 || targetX >= BakedSize || targetY < 0 || targetY >= BakedSize)
                    continue;

                Color fg = overlayPixels[y * overlayWidth + x];
                int target = targetY * BakedSize + targetX;
                combinedPixels[target] = fg.a * fg + (1f - fg.a) * combinedPixels[target];
            }
        }

        combined.SetPixels(combinedPixels);
        combined.Apply();
        return Sprite.Create(combined, new Rect(0, 0, BakedSize, BakedSize), new Vector2(0.5f, 0.5f), background.pixelsPerUnit);
    }
}
