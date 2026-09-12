using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace HoldYourGround.Menu
{
    public class MainMenuScene : SceneControllerBase
    {
        [SerializeField, FormerlySerializedAs("CameraPrefab")] private GameObject cameraPrefab;
        [SerializeField, FormerlySerializedAs("CanvasPrefab")] private GameObject canvasPrefab;
        [SerializeField, FormerlySerializedAs("MainMenuPrefab")] private GameObject mainMenuPrefab;
        [SerializeField, FormerlySerializedAs("OptionsMenuPrefab")] private GameObject optionsMenuPrefab;
        [SerializeField, FormerlySerializedAs("EventSystemPrefab")] private GameObject eventSystemPrefab;

        protected override void Build(Transform parent)
        {
            if (Missing(cameraPrefab, nameof(cameraPrefab)) | Missing(canvasPrefab, nameof(canvasPrefab))
                | Missing(mainMenuPrefab, nameof(mainMenuPrefab)) | Missing(optionsMenuPrefab, nameof(optionsMenuPrefab))
                | Missing(eventSystemPrefab, nameof(eventSystemPrefab)))
                return;

            Instantiate(cameraPrefab, parent);
            var canvas = Instantiate(canvasPrefab, parent);
            Instantiate(mainMenuPrefab, canvas.transform);
            Instantiate(optionsMenuPrefab, canvas.transform).SetActive(false);
            Instantiate(eventSystemPrefab, parent);
        }
    }
}
