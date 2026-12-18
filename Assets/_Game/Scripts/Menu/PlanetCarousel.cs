using System.Collections.Generic;
using HoldYourGround.Content;
using HoldYourGround.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace HoldYourGround.Menu;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class PlanetCarousel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
    [Header("Position")]
    [SerializeField] private float yOffset;
    [Header("Carousel Settings")]
    [SerializeField, FormerlySerializedAs("_selectedIndex")] private float selectedIndex;
    [SerializeField, FormerlySerializedAs("TrueIndex")] private float trueIndex;
    [SerializeField, FormerlySerializedAs("AutoSnap")] private bool autoSnap;
    [SerializeField, Min(10f)] private float radiusX = 300f;
    [SerializeField, Min(10f)] private float radiusY = 150f;
    [SerializeField, Range(0.5f, 2f)] private float ellipseHeightFactor = 1f;
    [SerializeField, Range(0.1f, 2f)] private float maxScale = 2f;
    [SerializeField, Range(0.1f, 2f)] private float minScale = 0.1f;
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.3f;
    [SerializeField] private float snapDelay = 3f;
    [SerializeField, Range(0.01f, 1f)] private float snapSpeed = 0.5f;
    [SerializeField] private float dragSensitivity = 0.01f;
    [SerializeField] private float scrollSensitivity = 1f;
    [SerializeField] private float momentumDamping = 5f;
    [SerializeField] private TextMeshProUGUI planetDesc;
    [SerializeField, FormerlySerializedAs("UpdateInEditor")] private bool updateInEditor = true;
    [SerializeField] private bool spin;
    [SerializeField, Range(0f, 0.05f)] private float spinSpeed = 0.01f;

    private readonly List<RectTransform> planets = new();
    private readonly List<CanvasGroup> planetGroups = new();
    private float lastChangeTime;
    private float velocity;
    private float targetIndex;
    private int describedIndex = -1;
    private float laidOutIndex = float.NaN;

    public float SelectedIndex
    {
        get => selectedIndex;
        set
        {
            selectedIndex = value;
            WrapIndex();
            lastChangeTime = Time.unscaledTime;
            autoSnap = false;
            trueIndex = selectedIndex;
        }
    }

    private int RoundedIndex => planets.Count == 0 ? 0 : (int)Mathf.Repeat(Mathf.RoundToInt(trueIndex), planets.Count);

    private void OnEnable()
    {
        RefreshPlanets();
        if (!Application.isPlaying)
            return;

        LabelPlanets();

        // Reopening the selector starts on the planet already chosen, not wherever it was left.
        var content = ContentDatabase.PlanetsInOrder;
        for (int i = 0; i < content.Count && i < planets.Count; i++)
        {
            if (RunState.Current == null || content[i] != RunState.Current.SelectedPlanet)
                continue;
            velocity = 0f;
            SelectedIndex = i;
            targetIndex = i;
            PositionPlanets();
            break;
        }
    }

    private void OnTransformChildrenChanged() => RefreshPlanets();

    private void OnValidate()
    {
        if (!Application.isPlaying && updateInEditor)
            trueIndex = selectedIndex;
        RefreshPlanets();
    }

    private void Update()
    {
        if (!Application.isPlaying)
            return;

        // Unscaled so the carousel still answers if a pause menu ever freezes time on this screen.
        float deltaTime = Time.unscaledDeltaTime;
        if (spin) SelectedIndex += spinSpeed;

        if (velocity != 0f)
        {
            SelectedIndex += velocity * deltaTime;
            velocity *= Mathf.Exp(-momentumDamping * deltaTime);
            if (Mathf.Abs(velocity) < 1f)
                velocity = 0f;
        }

        if (!autoSnap && Time.unscaledTime - lastChangeTime > snapDelay)
        {
            autoSnap = true;
            targetIndex = Mathf.Round(trueIndex);
        }

        if (autoSnap)
        {
            float step = snapSpeed * deltaTime * 10f;
            float remaining = targetIndex - trueIndex;
            if (Mathf.Abs(remaining) > step)
            {
                trueIndex = Mathf.MoveTowards(trueIndex, targetIndex, step * Mathf.Max(1f, 2f * Mathf.Sqrt(Mathf.Abs(remaining))));
                WrapSnap();
            }
            else
            {
                trueIndex = targetIndex;
                SelectedIndex = targetIndex;
                autoSnap = false;
            }
        }
        else
        {
            trueIndex = selectedIndex;
        }

        // Writing the same positions every idle frame would still rebuild the canvas.
        if (trueIndex != laidOutIndex)
            PositionPlanets();
        DescribeSelectedPlanet();
    }

    private void DescribeSelectedPlanet()
    {
        int index = RoundedIndex;
        if (index == describedIndex || planetDesc == null)
            return;
        describedIndex = index;

        var content = ContentDatabase.PlanetsInOrder;
        planetDesc.text = index < content.Count
            ? $"{content[index].Name}\n{content[index].Description}"
            : "Uncharted\nNo landing data for this world yet.";
    }

    private void LabelPlanets()
    {
        var content = ContentDatabase.PlanetsInOrder;
        for (int i = 0; i < planets.Count; i++)
        {
            var label = planets[i].GetComponentInChildren<TextMeshProUGUI>();
            if (label == null)
            {
                Debug.LogError($"{name}: planet '{planets[i].name}' has no TextMeshProUGUI label");
                continue;
            }
            label.text = i < content.Count ? content[i].Name : "?";
        }
    }

    #region Layout
    private void RefreshPlanets()
    {
        planets.Clear();
        planetGroups.Clear();
        foreach (Transform child in transform)
        {
            if (child is not RectTransform rt)
                continue;

            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.localRotation = Quaternion.identity;
            if (!rt.TryGetComponent(out CanvasGroup group))
                group = rt.gameObject.AddComponent<CanvasGroup>();
            planets.Add(rt);
            planetGroups.Add(group);
        }
        PositionPlanets();
    }

    private void PositionPlanets()
    {
        int count = planets.Count;
        if (count == 0) return;
        WrapIndex();
        laidOutIndex = trueIndex;

        float angleOffset = trueIndex / count * 360f;
        for (int i = 0; i < count; i++)
        {
            float angle = (i * 360f / count - angleOffset - 90f) * Mathf.Deg2Rad;
            var planet = planets[i];
            planet.anchoredPosition = new Vector2(radiusX * Mathf.Cos(angle), radiusY * ellipseHeightFactor * Mathf.Sin(angle) + yOffset);

            float distance = Mathf.Min(Mathf.Abs(trueIndex - i), count - Mathf.Abs(trueIndex - i));
            float closeness = Mathf.Clamp01(1f - distance / (count / 2f));
            float scale;
            if (distance == 0) scale = maxScale * 3f;
            else if (distance <= 1) scale = Mathf.Lerp(maxScale * 1.2f, maxScale * 3f, Mathf.Pow(0.5f * closeness, 2f));
            else if (distance <= 2) scale = Mathf.Lerp(maxScale * 0.8f, maxScale * 1.2f, Mathf.Pow(closeness, 2f));
            else scale = Mathf.Lerp(minScale, maxScale, closeness);
            planet.localScale = new Vector3(scale, scale, scale);
            planetGroups[i].alpha = Mathf.Lerp(1f, minAlpha, 1f - closeness);
        }
    }

    private void WrapIndex()
    {
        int count = planets.Count;
        if (count == 0) return;
        selectedIndex = Mathf.Repeat(selectedIndex, count);
    }

    // Snapping runs past either end of the ring; shifting both ends of the move together keeps it continuous.
    private void WrapSnap()
    {
        float wrapped = Mathf.Repeat(trueIndex, planets.Count);
        targetIndex += wrapped - trueIndex;
        trueIndex = wrapped;
    }
    #endregion

    #region Button targets (referenced by name from the Planet Select UI prefab's UnityEvents; do not rename)
    public void ConfirmPlanet()
    {
        var content = ContentDatabase.PlanetsInOrder;
        int index = RoundedIndex;
        if (index >= content.Count) return;
        RunState.Current.SelectedPlanet = content[index];
        transform.parent.gameObject.SetActive(false);
    }

    public void SetPlanet(RectTransform planet)
    {
        velocity = 0f;
        float half = planets.Count / 2f;
        targetIndex = trueIndex + Mathf.Repeat(planets.IndexOf(planet) - trueIndex + half, planets.Count) - half;
        autoSnap = true;
    }

    public void IndexPlanet(bool forward = true)
    {
        velocity = 0f;
        float from = autoSnap ? targetIndex : trueIndex;
        targetIndex = Mathf.Round(from + (forward ? 1f : -1f));
        autoSnap = true;
    }
    #endregion

    #region Pointer input
    public void OnBeginDrag(PointerEventData eventData) => velocity = 0f;

    public void OnDrag(PointerEventData eventData) => SelectedIndex -= eventData.delta.x * dragSensitivity;

    public void OnEndDrag(PointerEventData eventData) => velocity = -eventData.delta.x * dragSensitivity * 10f;

    public void OnScroll(PointerEventData eventData) => velocity -= eventData.scrollDelta.y * scrollSensitivity;
    #endregion
}
