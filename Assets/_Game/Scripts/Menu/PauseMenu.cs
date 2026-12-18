using UnityEngine;
using UnityEngine.InputSystem;

namespace HoldYourGround.Menu;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject pauseBackground;
    [SerializeField] private InputActionReference pauseAction;

    private void Awake()
    {
        if (pauseMenuUI == null) Debug.LogError($"{name}: pauseMenuUI is not assigned");
        if (pauseBackground == null) Debug.LogError($"{name}: pauseBackground is not assigned");
        if (pauseAction == null) Debug.LogError($"{name}: pauseAction is not assigned");
    }

    private void OnEnable()
    {
        if (pauseAction == null) return;
        pauseAction.action.performed += OnPausePerformed;
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed -= OnPausePerformed;
            pauseAction.action.Disable();
        }

        // Leaving the scene while paused would otherwise carry a frozen clock into the next one.
        if (IsPaused)
        {
            Time.timeScale = 1f;
            IsPaused = false;
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext _) => SetPaused(!IsPaused);

    #region Button targets (referenced by name from UnityEvents; do not rename)
    public void Resume() => SetPaused(false);

    public void Quit() => Application.Quit();
    #endregion

    private void SetPaused(bool paused)
    {
        pauseMenuUI.SetActive(paused);
        pauseBackground.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        IsPaused = paused;
    }
}
