// HUDController.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class HUDButtonConfig
{
    public Button prefab;
    public Sprite sprite;
    public Color color = Color.white;
    public System.Action onClick;
}

public class HUDController : MonoBehaviour
{
    private RTSController rts;
    private RectTransform containerRect;
    private HorizontalLayoutGroup layout;
    private ContentSizeFitter fitter;
    private Canvas canvas;

    private readonly List<Button> currentButtons = new List<Button>();
    private Coroutine swapRoutine;

    private float moveDuration = 0.25f;

    public void Init(
        RTSController rtsController,
        List<HUDButtonConfig> defaultButtons,
        List<HUDButtonConfig> minerButtons,
        Canvas canvas)
    {
        this.canvas = canvas;
        rts = rtsController;

        // Container
        var go = new GameObject("HUDButtons");
        containerRect = go.AddComponent<RectTransform>();
        go.transform.SetParent(canvas.transform, false);

        // Anchor doesn't really matter now
        containerRect.anchorMin = new Vector2(0.5f, 0f);
        containerRect.anchorMax = new Vector2(0.5f, 0f);
        containerRect.pivot = new Vector2(0.5f, 0f);
        containerRect.anchoredPosition = new Vector2(0f, 50f);

        layout = go.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.LowerCenter;
        layout.spacing = 20f;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        fitter = go.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Subscribe AFTER init
        rts.OnUnitSelected += (unit) =>
        {
            SwapTo(unit != null ? minerButtons : defaultButtons);
        };

        // Initial set
        SwapTo(defaultButtons, instant: true);
    }

    private void SwapTo(List<HUDButtonConfig> newConfigs, bool instant = false)
    {
        if (swapRoutine != null) StopCoroutine(swapRoutine);
        swapRoutine = StartCoroutine(SwapButtonsRoutine(newConfigs, instant));
    }

    private IEnumerator SwapButtonsRoutine(List<HUDButtonConfig> newConfigs, bool instant)
    {
        // --- Animate OUT old ---
        if (currentButtons.Count > 0)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);

            // Capture start world positions
            var start = new List<Vector3>(currentButtons.Count);
            foreach (var b in currentButtons)
                start.Add(b.transform.position);

            // Bottom center in screen space → canvas local space
            Vector2 screenPos = new Vector2(Screen.width / 2f, 0f);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                screenPos,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                out Vector2 bottomCenterLocal);

            if (!instant)
            {
                float t = 0f;
                while (t < moveDuration)
                {
                    t += Time.deltaTime;
                    float k = t / moveDuration;
                    for (int i = 0; i < currentButtons.Count; i++)
                    {
                        RectTransform rt = currentButtons[i].GetComponent<RectTransform>();
                        Vector3 worldTarget = canvas.transform.TransformPoint(bottomCenterLocal);
                        rt.position = Vector3.Lerp(start[i], worldTarget, k);
                        rt.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, k);
                    }
                    yield return null;
                }
            }

            foreach (var b in currentButtons)
                if (b) Destroy(b.gameObject);
            currentButtons.Clear();
        }

        yield return null;

        // --- Create IN new ---
        layout.enabled = true;

        foreach (var cfg in newConfigs)
        {
            var btn = Instantiate(cfg.prefab, containerRect);
            var img = btn.GetComponent<Image>();
            if (img)
            {
                img.sprite = cfg.sprite;
                img.color = cfg.color;
                img.type = Image.Type.Sliced;
            }

            btn.onClick.RemoveAllListeners();
            if (cfg.onClick != null)
                btn.onClick.AddListener(() => cfg.onClick.Invoke());

            currentButtons.Add(btn);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);

        // Record target world positions
        var target = new List<Vector3>(currentButtons.Count);
        foreach (var b in currentButtons)
            target.Add(b.transform.position);

        layout.enabled = false;

        // Start all at bottom center
        Vector2 screenPos2 = new Vector2(Screen.width / 2f, 0f);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            screenPos2,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out Vector2 bottomCenterLocal2);
        Vector3 worldStart = canvas.transform.TransformPoint(bottomCenterLocal2);

        foreach (var b in currentButtons)
        {
            b.transform.position = worldStart;
            b.transform.localScale = Vector3.zero;
        }

        if (!instant)
        {
            float t = 0f;
            while (t < moveDuration)
            {
                t += Time.deltaTime;
                float k = t / moveDuration;
                for (int i = 0; i < currentButtons.Count; i++)
                {
                    RectTransform rt = currentButtons[i].GetComponent<RectTransform>();
                    rt.position = Vector3.Lerp(worldStart, target[i], k);
                    rt.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, k);
                }
                yield return null;
            }
        }

        layout.enabled = true;
        foreach (var b in currentButtons)
        {
            var rt = b.GetComponent<RectTransform>();
            rt.localScale = Vector3.one;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);
        swapRoutine = null;
    }
}
