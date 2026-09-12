using HoldYourGround.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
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
            {
                controller.PreviewSetup();
                MarkDirty(controller);
            }
            if (GUILayout.Button("Clear Preview"))
            {
                controller.ClearPreview();
                MarkDirty(controller);
            }
        }

        // Spawning/destroying through code doesn't dirty the scene, so Ctrl+S would silently save nothing.
        private static void MarkDirty(SceneControllerBase controller)
        {
            if (!Application.isPlaying)
                EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
        }
    }
}
