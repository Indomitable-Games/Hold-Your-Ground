using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SceneManagerBase), true)] // true = works for subclasses
public class SceneInitBaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SceneManagerBase script = (SceneManagerBase)target;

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
