using Assets.Scripts.Objects;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

namespace Assets.Scripts.Handlers
{
    class DynamicButtonHandler : MonoBehaviour
    {
        private Coroutine swapRoutine;
        private readonly List<Button> currentButtons = new List<Button>();

        private Canvas canvas;
        private RectTransform containerRect;
        private HorizontalLayoutGroup layout;

        private float moveDuration = 0.25f;
        private bool isInit = false;

        public void Init(Canvas canvas, float spacing = 20, float moveDuration = .25f)
        {
            this.canvas = canvas;
            this.moveDuration = moveDuration;
            CreateContainer(spacing);
            isInit = true;
        }

        public void CreateContainer(float spacing)
        {

            // Create container
            var go = new GameObject("HUDButtons");
            containerRect = go.AddComponent<RectTransform>();
            go.transform.SetParent(canvas.transform, false);

            // Anchoring and position
            containerRect.anchorMin = new Vector2(0.5f, 0f);
            containerRect.anchorMax = new Vector2(0.5f, 0f);
            containerRect.pivot = new Vector2(0.5f, 0f);
            containerRect.anchoredPosition = new Vector2(0f, 50f);

            // Layout setup
            layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.LowerCenter;
            layout.spacing = spacing;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            // Fitter
            var fitter = go.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        }


        public void SwapTo(List<HUDButtonConfig> newConfigs, bool instant = false)
        {
            if (!isInit)
                Debug.LogError("Called swap without init");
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
}
