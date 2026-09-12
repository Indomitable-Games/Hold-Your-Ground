using UnityEngine;
using UnityEngine.InputSystem;

namespace HoldYourGround.Menu
{
    public class PauseMenu : MonoBehaviour
    {
        public static bool IsPaused { get; private set; }

        [SerializeField] private GameObject pauseMenuUI;
        [SerializeField] private GameObject pauseBackground;
        [SerializeField] private InputActionReference pauseAction;

        private void OnEnable()
        {
            pauseAction.action.performed += OnPausePerformed;
            pauseAction.action.Enable();
        }

        private void OnDisable()
        {
            pauseAction.action.performed -= OnPausePerformed;
            pauseAction.action.Disable();
        }

        private void OnPausePerformed(InputAction.CallbackContext _)
        {
            if (IsPaused) Resume();
            else Pause();
        }

        #region Button targets (referenced by name from UnityEvents; do not rename)
        public void Resume() => SetPaused(false);

        public void Quit() => Application.Quit();
        #endregion

        private void Pause() => SetPaused(true);

        private void SetPaused(bool paused)
        {
            pauseMenuUI.SetActive(paused);
            pauseBackground.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;
            IsPaused = paused;
        }
    }
}
