using UnityEngine;

namespace HoldYourGround.Core
{
    /// <summary>
    /// A scene is an empty root with one of these on it; everything else is spawned from prefabs by Build().
    /// The editor inspector calls PreviewSetup()/ClearPreview() so the same spawn list can be inspected without playing.
    /// </summary>
    public abstract class SceneControllerBase : MonoBehaviour
    {
        protected abstract void Build(Transform parent);

        public void PreviewSetup()
        {
            ClearPreview();
            GameBootstrap.EnsureInitialized();
            Build(transform);
        }

        public void ClearPreview()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }
        }

        private void Start()
        {
            ClearPreview();
            Build(transform);
        }

        protected static bool Missing(Object reference, string fieldName)
        {
            if (reference != null)
                return false;
            Debug.LogError($"{fieldName} is not assigned on the scene controller");
            return true;
        }
    }
}
