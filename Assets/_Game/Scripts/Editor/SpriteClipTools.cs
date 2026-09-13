using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HoldYourGround.Editor;

// Shared by the prefab builders: reads frame PNGs, sets their importers, and writes sprite-swap clips.
public static class SpriteClipTools
{
    public const string ZombiePrefab = "Assets/_Game/Prefabs/Battle/Zombie.prefab";
    private const float AlphaThreshold = 0.1f;

    public readonly struct Frame
    {
        public readonly RectInt Opaque;
        public readonly int Width;
        public readonly int Height;
        // Opaque pixel count per column, left to right.
        public readonly int[] ColumnHeights;
        // A blank frame (the packs use one as a flash between growth stages).
        public bool IsEmpty => Opaque.width == 0;

        public Frame(RectInt opaque, int width, int height, int[] columnHeights)
        {
            Opaque = opaque;
            Width = width;
            Height = height;
            ColumnHeights = columnHeights;
        }
    }

    public static string[] FramePaths(string folder)
    {
        string[] paths = Directory.GetFiles(folder, "*.png").Select(p => p.Replace('\\', '/')).OrderBy(p => p, StringComparer.Ordinal).ToArray();
        if (paths.Length == 0)
            throw new InvalidOperationException($"no frames in {folder}");
        return paths;
    }

    // Reads the PNG straight from disk so the importer's isReadable setting doesn't matter.
    // Pixel rows run bottom-up, so Opaque.yMin is the feet.
    public static Frame ReadFrame(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.LoadImage(File.ReadAllBytes(path));
        Color32[] pixels = texture.GetPixels32();
        int w = texture.width, h = texture.height;
        int xMin = w, xMax = -1, yMin = h, yMax = -1;
        var columnHeights = new int[w];
        byte alphaCutoff = (byte)(AlphaThreshold * 255);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            if (pixels[y * w + x].a <= alphaCutoff) continue;
            columnHeights[x]++;
            if (x < xMin) xMin = x;
            if (x > xMax) xMax = x;
            if (y < yMin) yMin = y;
            if (y > yMax) yMax = y;
        }
        UnityEngine.Object.DestroyImmediate(texture);
        if (xMax < 0)
            return new Frame(new RectInt(0, 0, 0, 0), w, h, columnHeights);
        return new Frame(new RectInt(xMin, yMin, xMax - xMin + 1, yMax - yMin + 1), w, h, columnHeights);
    }

    // Normalised pivot at the bottom of the frame's bulk: the centre of the columns at least `bulkFraction`
    // as tall as the tallest one. A turret's body, not its barrel; a cube's centre.
    public static Vector2 BulkPivot(Frame frame, float bulkFraction = 0.7f)
    {
        int tallest = 0;
        foreach (int height in frame.ColumnHeights)
            tallest = Mathf.Max(tallest, height);
        int threshold = Mathf.CeilToInt(tallest * bulkFraction);
        long sum = 0;
        int count = 0;
        for (int x = 0; x < frame.ColumnHeights.Length; x++)
        {
            if (frame.ColumnHeights[x] < threshold) continue;
            sum += x;
            count++;
        }
        float centreX = count > 0 ? (float)sum / count : (frame.Opaque.xMin + frame.Opaque.xMax) * 0.5f;
        return new Vector2(centreX / frame.Width, frame.Opaque.yMin / (float)frame.Height);
    }

    // Normalised pivot between the feet of frame 0, lifted by `feetToPivotUnits` (0 = pivot on the ground).
    public static Vector2 FeetPivot(Frame first, float pixelsPerUnit, float feetToPivotUnits = 0f)
    {
        RectInt opaque = first.Opaque;
        return new Vector2((opaque.xMin + opaque.xMax) * 0.5f / first.Width, (opaque.yMin + feetToPivotUnits * pixelsPerUnit) / first.Height);
    }

    public static void ConfigureSpriteImporter(string path, float pixelsPerUnit, Vector2 pivot)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.textureType = TextureImporterType.Sprite;
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.spritePixelsPerUnit = pixelsPerUnit;
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        settings.spriteMeshType = SpriteMeshType.Tight;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    public static Sprite[] ImportFrames(string[] paths, float pixelsPerUnit, Vector2 pivot)
    {
        foreach (string path in paths)
            ConfigureSpriteImporter(path, pixelsPerUnit, pivot);
        return paths.Select(AssetDatabase.LoadAssetAtPath<Sprite>).ToArray();
    }

    // Creates or overwrites (keeping the GUID) a clip that swaps the SpriteRenderer's sprite each frame.
    public static AnimationClip WriteClip(string path, Sprite[] frames, int frameRate, bool loop, params AnimationEvent[] events)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (!clip)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.ClearCurves();
        clip.frameRate = frameRate;

        var keys = new ObjectReferenceKeyframe[frames.Length];
        for (int i = 0; i < frames.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / (float)frameRate, value = frames[i] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AnimationUtility.SetAnimationEvents(clip, events);

        EditorUtility.SetDirty(clip);
        return clip;
    }

    public static AnimationEvent EventAtFrame(string functionName, int frame, int frameRate) =>
        new() { time = frame / (float)frameRate, functionName = functionName };

    // Every hand-placed sprite in the game uses the Zombie prefab's lit sprite material.
    public static Material ReferenceSpriteMaterial()
    {
        var reference = AssetDatabase.LoadAssetAtPath<GameObject>(ZombiePrefab);
        if (!reference)
            throw new InvalidOperationException($"{ZombiePrefab} not found; needed for the sprite material");
        return reference.GetComponent<SpriteRenderer>().sharedMaterial;
    }
}
