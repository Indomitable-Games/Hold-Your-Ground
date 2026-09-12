using HoldYourGround.Core;
using UnityEditor;
using UnityEngine;

namespace HoldYourGround.Editor
{
    [CustomEditor(typeof(SceneControllerBase), editorForChildClasses: true)]
    public class SceneControllerInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var controller = (SceneControllerBase)target;
            GUILayout.Space(10);
            if (GUILayout.Button("Preview Setup"))
                controller.PreviewSetup();
            if (GUILayout.Button("Clear Preview"))
                controller.ClearPreview();
        }
    }
}
