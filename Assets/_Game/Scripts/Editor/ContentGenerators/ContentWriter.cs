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
        var settings = new JsonSerializerSettings { Formatting = Formatting.Indented, NullValueHandling = NullValueHandling.Ignore };
        // LF + trailing newline so the generated files match what git checks out.
        string json = JsonConvert.SerializeObject(content, settings).Replace("\r\n", "\n") + "\n";
        File.WriteAllText(path, json);
        AssetDatabase.Refresh();
        Debug.Log($"Wrote {path}");
    }
}
