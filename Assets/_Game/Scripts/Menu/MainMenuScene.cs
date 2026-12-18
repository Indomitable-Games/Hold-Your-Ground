using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace HoldYourGround.Menu;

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

        // Each menu selects its first control as it enables, so the EventSystem must exist first
        // and the options menu must be hidden before the main menu takes the selection.
        Instantiate(eventSystemPrefab, parent);
        Instantiate(cameraPrefab, parent);
        var canvas = Instantiate(canvasPrefab, parent);
        var optionsMenu = Instantiate(optionsMenuPrefab, canvas.transform);
        optionsMenu.SetActive(false);
        var mainMenu = Instantiate(mainMenuPrefab, canvas.transform);
        mainMenu.GetComponent<MainMenu>().Init(optionsMenu);
        optionsMenu.GetComponent<SettingsMenu>().Init(mainMenu);
    }
}
