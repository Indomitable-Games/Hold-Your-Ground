using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Shared.UI
{
    public class DynamicButtonBar : MonoBehaviour
    {
        private Canvas canvas;
        private Button buttonPrefab;
        private RectTransform container;
        private HorizontalLayoutGroup layout;
        private float moveDuration;
        private readonly List<Button> currentButtons = new();
        private readonly List<HudButtonConfig> currentConfigs = new();
        private Coroutine swapRoutine;

        public void Init(Canvas canvas, Button buttonPrefab, float spacing = 20f, float moveDuration = 0.25f)
        {
            this.canvas = canvas;
            this.buttonPrefab = buttonPrefab;
            this.moveDuration = moveDuration;

            var go = new GameObject("HUDButtons");
            container = go.AddComponent<RectTransform>();
            go.transform.SetParent(canvas.transform, false);
            container.anchorMin = new Vector2(0.5f, 0f);
            container.anchorMax = new Vector2(0.5f, 0f);
            container.pivot = new Vector2(0.5f, 0f);
            container.anchoredPosition = new Vector2(0f, 50f);

            layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.LowerCenter;
            layout.spacing = spacing;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            go.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        public void SwapTo(List<HudButtonConfig> configs, bool instant = false)
        {
            if (container == null)
            {
                Debug.LogError($"{name}: SwapTo called before Init");
                return;
            }
            if (swapRoutine != null) StopCoroutine(swapRoutine);
            swapRoutine = StartCoroutine(SwapButtons(configs, instant));
        }

        private IEnumerator SwapButtons(List<HudButtonConfig> configs, bool instant)
        {
            Vector3 bottomCenter = BottomCenterWorld();

            if (currentButtons.Count > 0)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(container);
                var start = currentButtons.ConvertAll(b => b.transform.position);
                if (!instant)
                    yield return Animate(i => start[i], _ => bottomCenter, Vector3.one, Vector3.zero);

                foreach (var button in currentButtons)
                    if (button) Destroy(button.gameObject);
                currentButtons.Clear();
                currentConfigs.Clear();
            }

            yield return null;

            layout.enabled = true;
            foreach (var config in configs)
            {
                var button = Instantiate(buttonPrefab, container);
                var image = button.GetComponent<Image>();
                if (image)
                {
                    image.sprite = config.Sprite;
                    image.color = config.Color;
                    image.type = Image.Type.Simple;
                    image.preserveAspect = true;
                }
                button.onClick.RemoveAllListeners();
                if (config.OnClick != null)
                    button.onClick.AddListener(() => config.OnClick());
                currentButtons.Add(button);
                currentConfigs.Add(config);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(container);
            var targets = currentButtons.ConvertAll(b => b.transform.position);

            // Layout is paused so the buttons can be animated in from the bottom without it snapping them back.
            layout.enabled = false;
            foreach (var button in currentButtons)
            {
                button.transform.position = bottomCenter;
                button.transform.localScale = Vector3.zero;
            }
            if (!instant)
                yield return Animate(_ => bottomCenter, i => targets[i], Vector3.zero, Vector3.one);

            layout.enabled = true;
            foreach (var button in currentButtons)
                button.transform.localScale = Vector3.one;
            LayoutRebuilder.ForceRebuildLayoutImmediate(container);
            swapRoutine = null;
        }

        private void Update()
        {
            for (int i = 0; i < currentConfigs.Count; i++)
                if (currentButtons[i])
                    currentButtons[i].interactable = currentConfigs[i].Enabled?.Invoke() ?? true;
        }

        private IEnumerator Animate(System.Func<int, Vector3> from, System.Func<int, Vector3> to, Vector3 scaleFrom, Vector3 scaleTo)
        {
            float t = 0f;
            while (t < moveDuration)
            {
                t += Time.deltaTime;
                float k = t / moveDuration;
                for (int i = 0; i < currentButtons.Count; i++)
                {
                    currentButtons[i].transform.position = Vector3.Lerp(from(i), to(i), k);
                    currentButtons[i].transform.localScale = Vector3.Lerp(scaleFrom, scaleTo, k);
                }
                yield return null;
            }
        }

        private Vector3 BottomCenterWorld()
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                new Vector2(Screen.width / 2f, 0f),
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                out Vector2 local);
            return canvas.transform.TransformPoint(local);
        }
    }
}
