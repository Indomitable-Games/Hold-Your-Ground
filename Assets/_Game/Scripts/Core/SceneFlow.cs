using UnityEngine.SceneManagement;

namespace HoldYourGround.Core;

public static class SceneFlow
{
    public static void Load(GameScene scene) => SceneManager.LoadScene(scene.ToString());
}
