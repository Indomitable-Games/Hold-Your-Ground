using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    private RTSController rts;

    /// <summary>
    /// Initialize HUD with a single build button.
    /// </summary>
    /// <param name="rtsController">Reference to RTSController</param>
    /// <param name="buttonPrefab">Prefab of a UI Button (must have Button + Image)</param>
    /// <param name="wallPrefab">Prefab of the world object to build (e.g. Wall)</param>
    /// <param name="wallSprite">Sprite for the button background</param>
    /// <param name="canvas">Target canvas to parent the button under</param>
    public void Init(RTSController rtsController, Button buttonPrefab, GameObject wallPrefab, Sprite wallSprite, Canvas canvas)
    {
        rts = rtsController;

        // Create button under given canvas
        var wallButton = Instantiate(buttonPrefab, canvas.transform);

        // --- POSITION: bottom center ---
        RectTransform rect = wallButton.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f); // bottom center
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, 50f); // 50px above bottom edge

        // --- SPRITE as background ---
        Image image = wallButton.GetComponent<Image>();
        if (image != null && wallSprite != null)
        {
            image.sprite = wallSprite;
            image.type = Image.Type.Sliced; // prevents stretching
        }

        // Hook button click → enter build mode
        wallButton.onClick.AddListener(() => rts.EnterBuildMode(wallPrefab));
    }
}
