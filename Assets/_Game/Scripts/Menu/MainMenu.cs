using HoldYourGround.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HoldYourGround.Menu;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Selectable firstSelected; // gives keyboard and gamepad navigation a starting point

    private GameObject optionsMenu;

    public void Init(GameObject optionsMenu) => this.optionsMenu = optionsMenu;

    private void OnEnable()
    {
        if (EventSystem.current != null && firstSelected != null)
            EventSystem.current.SetSelectedGameObject(firstSelected.gameObject);
    }

    #region Button targets (referenced by name from the MainMenu prefab's UnityEvents; do not rename)
    public void PlayGame() => SceneFlow.Load(GameScene.Ship);

    public void OpenOptions()
    {
        optionsMenu.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Quit() => Application.Quit();
    #endregion
}
