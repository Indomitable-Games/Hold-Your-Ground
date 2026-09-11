using System.IO;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace HoldYourGround.Editor.ContentGenerators;

public static class ContentWriter
{
    private const string ContentRoot = "Assets/Resources/Content";

    public static void Write(string folder, string fileName, object content)
    {
        string path = $"{ContentRoot}/{folder}/{fileName}.json";
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, JsonConvert.SerializeObject(content, Formatting.Indented));
        AssetDatabase.Refresh();
        Debug.Log($"Wrote {path}");
    }
}
