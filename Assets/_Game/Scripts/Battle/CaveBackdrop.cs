using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Battle;

public class CaveBackdrop : MonoBehaviour
{
    private const float BackgroundScale = 3.5f;
    private const float BackgroundParallax = 0.95f;
    // Canvas units the silhouettes slide per world unit the camera pans.
    private const float StalactiteParallax = 10f;
    private const int MinSpacing = 400;
    private const int MaxSpacing = 800;
    private const int MinWidth = 100;
    private const int MaxWidth = 300;

    private Transform background;
    private RectTransform stalactiteParent;
    private readonly List<RectTransform> stalactites = new();
    private float stripWidth;
    private float lastCameraX;

    public void Init(Sprite backgroundSprite, List<Sprite> silhouettes, Canvas canvas)
    {
        // Beside the canvas, not under it: this is a world-space sprite and must not pick up the canvas scale.
        var renderer = new GameObject("Background").AddComponent<SpriteRenderer>();
        renderer.transform.SetParent(transform, false);
        renderer.sprite = backgroundSprite;
        renderer.sortingOrder = -10;
        background = renderer.transform;
        background.localScale = Vector3.one * BackgroundScale;

        stalactiteParent = new GameObject("Stalactites", typeof(RectTransform)).GetComponent<RectTransform>();
        stalactiteParent.SetParent(canvas.transform, false);
        stalactiteParent.anchorMin = Vector2.zero;
        stalactiteParent.anchorMax = Vector2.one;
        stalactiteParent.sizeDelta = Vector2.zero;
        // Behind the HUD in draw order; the silhouettes are decoration and must never swallow button clicks.
        stalactiteParent.SetAsFirstSibling();
        // Its own canvas, so sliding the silhouettes every pan doesn't rebuild the HUD's meshes too.
        stalactiteParent.gameObject.AddComponent<Canvas>();

        // Twice the canvas so a window that is widened mid-battle still has silhouettes to its edges.
        stripWidth = stalactiteParent.rect.width * 2f;
        for (float x = -stripWidth / 2f; x < stripWidth / 2f; x += Random.Range(MinSpacing, MaxSpacing))
            SpawnStalactite(silhouettes[Random.Range(0, silhouettes.Count)], x);
    }

    public void Follow(Vector3 cameraPosition)
    {
        background.position = new Vector3(cameraPosition.x * BackgroundParallax, cameraPosition.y * BackgroundParallax * 0.5f, 10f);

        float shift = (cameraPosition.x - lastCameraX) * StalactiteParallax;
        lastCameraX = cameraPosition.x;
        if (shift == 0f) return;
        foreach (var stalactite in stalactites)
        {
            // Wrapping around the strip keeps the row endless without ever spawning more.
            float x = Mathf.Repeat(stalactite.anchoredPosition.x - shift + stripWidth / 2f, stripWidth) - stripWidth / 2f;
            stalactite.anchoredPosition = new Vector2(x, stalactite.anchoredPosition.y);
        }
    }

    private void SpawnStalactite(Sprite sprite, float x)
    {
        var image = new GameObject("Stalactite").AddComponent<Image>();
        image.transform.SetParent(stalactiteParent, false);
        image.sprite = sprite;
        image.color = Color.black;
        image.raycastTarget = false;

        float width = Random.Range(MinWidth, MaxWidth);
        bool onCeiling = Random.value > 0.5f;
        var rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, onCeiling ? 1f : 0f);
        // The art hangs from its top edge; floor ones are flipped, so that same edge lands on the bottom of the screen.
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(width, width * sprite.rect.height / sprite.rect.width);
        rect.anchoredPosition = new Vector2(x, 0f);
        rect.localScale = new Vector3(Random.value < 0.5f ? -1f : 1f, onCeiling ? 1f : -1f, 1f);

        stalactites.Add(rect);
    }
}
