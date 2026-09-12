using HoldYourGround.Core;
using UnityEngine;

namespace HoldYourGround.Menu
{
    public class MainMenu : MonoBehaviour
    {
        #region Button targets (referenced by name from the MainMenu prefab's UnityEvents; do not rename)
        public void PlayGame() => SceneFlow.Load(GameScene.Ship);

        public void Quit() => Application.Quit();
        #endregion
    }
}
