using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HoldYourGround.Menu;

public class SettingsMenu : MonoBehaviour
{
    // Must match the parameter exposed on MainMixer.
    private const string VolumeParameter = "volume";
    // PlayerPrefs key; renaming it forgets every player's saved volume. Resolution, fullscreen and quality need no key: the player saves those itself.
    private const string VolumePref = "settings.volume";
    // Silence is minus infinity decibels; the mixer treats -80 dB as off.
    private const float MinVolume = 0.0001f;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Slider volumeSlider;

    private GameObject mainMenu;
    private List<Vector2Int> resolutions;

    /// <summary>Also applies the saved volume, so it takes effect before the menu is ever opened.</summary>
    public void Init(GameObject mainMenu)
    {
        this.mainMenu = mainMenu;
        if (audioMixer == null)
        {
            Debug.LogError($"{name}: audioMixer is not assigned, so volume can't be applied");
            return;
        }
        audioMixer.SetFloat(VolumeParameter, ToDecibels(PlayerPrefs.GetFloat(VolumePref, 1f)));
    }

    private void Start()
    {
        // Screen.resolutions repeats each size once per refresh rate.
        var current = new Vector2Int(Screen.width, Screen.height);
        resolutions = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height))
            .Append(current)
            .Distinct()
            .OrderByDescending(r => r.x * r.y)
            .ToList();

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(resolutions.ConvertAll(r => $"{r.x} x {r.y}"));

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(QualitySettings.names.ToList());

        // Without notify: showing the current settings must not re-apply them.
        resolutionDropdown.SetValueWithoutNotify(resolutions.IndexOf(current));
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumePref, 1f));
    }

    private void OnEnable()
    {
        if (EventSystem.current != null && resolutionDropdown != null)
            EventSystem.current.SetSelectedGameObject(resolutionDropdown.gameObject);
    }

    private static float ToDecibels(float volume) => Mathf.Log10(Mathf.Clamp(volume, MinVolume, 1f)) * 20f;

    #region Control targets (referenced by name from the Options Menu prefab's UnityEvents; do not rename)
    public void SetResolution(int index) => Screen.SetResolution(resolutions[index].x, resolutions[index].y, Screen.fullScreenMode);

    /// <param name="volume">Linear loudness, 0 to 1.</param>
    public void SetVolume(float volume)
    {
        audioMixer.SetFloat(VolumeParameter, ToDecibels(volume));
        PlayerPrefs.SetFloat(VolumePref, volume);
    }

    public void SetQuality(int level) => QualitySettings.SetQualityLevel(level);

    public void SetFullscreen(bool fullscreen) => Screen.fullScreen = fullscreen;

    public void Back()
    {
        PlayerPrefs.Save();
        mainMenu.SetActive(true);
        gameObject.SetActive(false);
    }
    #endregion
}
