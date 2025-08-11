using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SceneInitBase), true)] // true = works for subclasses
public class SceneInitBaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SceneInitBase script = (SceneInitBase)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Preview Setup"))
        {
            script.PreviewSetup();
        }

        if (GUILayout.Button("Clear Preview"))
        {
            script.ClearPreview();
        }
    }
}
