using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class HUDController : MonoBehaviour
{
    private RTSController rts;
    private GameObject buttonContainer;
    private List<Button> currentButtons = new List<Button>();

    private float moveDuration;

    [System.Serializable]
    public class HUDButtonConfig
    {
        public Button prefab;
        public Sprite sprite;
        public Color color = Color.white;
        public System.Action onClick;
    }


    public void Init(RTSController rtsController,
                     List<HUDButtonConfig> defaultButtons,
                     List<HUDButtonConfig> minerButtons,
                     float animationSettings,
                     Canvas canvas)
    {
        moveDuration = animationSettings;
        rts = rtsController;
        rts.OnUnitSelected += (unit) =>
        {
            if (unit != null)
                StartCoroutine(SwapButtons(minerButtons));
            else
                StartCoroutine(SwapButtons(defaultButtons));
        };

        // Create container
        buttonContainer = new GameObject("HUDButtons");
        RectTransform containerRect = buttonContainer.AddComponent<RectTransform>();
        buttonContainer.transform.SetParent(canvas.transform);

        // Anchor bottom center
        containerRect.anchorMin = new Vector2(0.5f, 0f);
        containerRect.anchorMax = new Vector2(0.5f, 0f);
        containerRect.pivot = new Vector2(0.5f, 0f);
        containerRect.anchoredPosition = new Vector2(0f, 50f);

        // Layout group
        var layout = buttonContainer.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.LowerCenter;
        layout.spacing = 20f;
        layout.childControlHeight = false;
        layout.childControlWidth = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        var fitter = buttonContainer.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Spawn default buttons
        StartCoroutine(SwapButtons(defaultButtons, instant: true));
    }

    private IEnumerator SwapButtons(List<HUDButtonConfig> newConfigs, bool instant = false)
    {
        // Animate out old
        if (currentButtons.Count > 0)
        {
            Vector3 centerPos = buttonContainer.GetComponent<RectTransform>().anchoredPosition;
            float t = 0f;
            List<Vector3> startPos = new List<Vector3>();
            foreach (var b in currentButtons)
                startPos.Add(b.GetComponent<RectTransform>().anchoredPosition);

            while (t < moveDuration && !instant)
            {
                t += Time.deltaTime;
                float lerp = t / moveDuration;
                for (int i = 0; i < currentButtons.Count; i++)
                {
                    if (currentButtons[i] != null)
                    {
                        RectTransform rt = currentButtons[i].GetComponent<RectTransform>();
                        rt.anchoredPosition = Vector3.Lerp(startPos[i], Vector3.zero, lerp);
                    }
                }
                yield return null;
            }

            // Destroy old buttons
            foreach (var b in currentButtons)
                if (b != null) Destroy(b.gameObject);
            currentButtons.Clear();
        }

        yield return null;

        // Create new
        foreach (var cfg in newConfigs)
        {
            Button btn = Instantiate(cfg.prefab, buttonContainer.transform);
            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = cfg.sprite;
                img.color = cfg.color;
            }

            btn.onClick.RemoveAllListeners();
            if (cfg.onClick != null)
                btn.onClick.AddListener(() => cfg.onClick.Invoke());

            currentButtons.Add(btn);

            // Start in center
            RectTransform rt = btn.GetComponent<RectTransform>();
            rt.anchoredPosition = Vector3.zero;
        }

        // Animate outwards
        float t2 = 0f;
        List<Vector3> targetPos = new List<Vector3>();
        foreach (var b in currentButtons)
            targetPos.Add(b.GetComponent<RectTransform>().anchoredPosition);

        while (t2 < moveDuration && !instant)
        {
            t2 += Time.deltaTime;
            float lerp = t2 / moveDuration;
            for (int i = 0; i < currentButtons.Count; i++)
            {
                RectTransform rt = currentButtons[i].GetComponent<RectTransform>();
                rt.anchoredPosition = Vector3.Lerp(Vector3.zero, targetPos[i], lerp);
            }
            yield return null;
        }
    }
}
