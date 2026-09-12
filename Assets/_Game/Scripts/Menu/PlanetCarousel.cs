using System.Collections.Generic;
using HoldYourGround.Content;
using HoldYourGround.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HoldYourGround.Menu
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class PlanetCarousel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        [Header("Position")]
        [SerializeField] private float yOffset;
        [Header("Carousel Settings")]
        [SerializeField] private float _selectedIndex;
        [SerializeField] private float TrueIndex;
        [SerializeField] private bool AutoSnap;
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
        [SerializeField] private bool UpdateInEditor = true;
        [SerializeField] private bool spin;
        [SerializeField, Range(0f, 0.05f)] private float spinSpeed = 0.01f;

        private readonly List<RectTransform> planets = new();
        private float lastChangeTime;
        private float velocity;
        private float targetIndex;
        private int describedIndex = -1;

        public float SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                _selectedIndex = value;
                WrapIndex();
                lastChangeTime = Time.time;
                AutoSnap = false;
                TrueIndex = _selectedIndex;
            }
        }

        private int RoundedIndex => planets.Count == 0 ? 0 : Mathf.RoundToInt(TrueIndex) % planets.Count;

        private void OnEnable() => LayoutPlanets();
        private void OnTransformChildrenChanged() => LayoutPlanets();
        private void OnValidate() => LayoutPlanets();

        private void Update()
        {
            if (spin) SelectedIndex += spinSpeed;
            if (UpdateInEditor) SelectedIndex = _selectedIndex;

            if (Mathf.Abs(velocity) > 0.01f)
            {
                SelectedIndex += velocity * Time.deltaTime;
                velocity *= Mathf.Exp(-momentumDamping * Time.deltaTime);
                if (Mathf.Abs(velocity) < 1f)
                    velocity = 0f;
            }

            if (!AutoSnap && Time.time - lastChangeTime > snapDelay)
            {
                AutoSnap = true;
                targetIndex = Mathf.Round(TrueIndex);
            }

            if (AutoSnap)
            {
                float step = snapSpeed * Time.deltaTime * 10f;
                float remaining = targetIndex - TrueIndex;
                if (Mathf.Abs(remaining) > step)
                {
                    TrueIndex += Mathf.Sign(remaining) * step * Mathf.Max(1f, 2f * Mathf.Sqrt(Mathf.Abs(remaining)));
                }
                else
                {
                    TrueIndex = targetIndex;
                    SelectedIndex = targetIndex;
                    AutoSnap = false;
                }
            }
            else
            {
                TrueIndex = _selectedIndex;
            }

            LayoutPlanets();
            if (Application.isPlaying)
                DescribeSelectedPlanet();
        }

        private void DescribeSelectedPlanet()
        {
            int index = RoundedIndex;
            if (index == describedIndex || planetDesc == null)
                return;
            describedIndex = index;

            var content = ContentDatabase.PlanetsInOrder;
            if (index >= content.Count)
            {
                planetDesc.text = "";
                Debug.LogError($"{name}: carousel slot {index} has no planet in content (only {content.Count} defined)");
                return;
            }
            planetDesc.text = $"{content[index].Name}\n{content[index].Description}";
        }

        #region Layout
        private void LayoutPlanets()
        {
            planets.Clear();
            foreach (Transform child in transform)
            {
                if (child is RectTransform rt)
                {
                    planets.Add(rt);
                    rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.localRotation = Quaternion.identity;
                }
            }

            int count = planets.Count;
            if (count == 0) return;
            WrapIndex();

            float angleOffset = TrueIndex / count * 360f;
            for (int i = 0; i < count; i++)
            {
                float angle = (i * 360f / count - angleOffset - 90f) * Mathf.Deg2Rad;
                var planet = planets[i];
                planet.anchoredPosition = new Vector2(radiusX * Mathf.Cos(angle), radiusY * ellipseHeightFactor * Mathf.Sin(angle) + yOffset);

                float distance = Mathf.Min(Mathf.Abs(TrueIndex - i), count - Mathf.Abs(TrueIndex - i));
                float closeness = Mathf.Clamp01(1f - distance / (count / 2f));
                float scale;
                if (distance == 0) scale = maxScale * 3f;
                else if (distance <= 1) scale = Mathf.Lerp(maxScale * 1.2f, maxScale * 3f, Mathf.Pow(0.5f * closeness, 2f));
                else if (distance <= 2) scale = Mathf.Lerp(maxScale * 0.8f, maxScale * 1.2f, Mathf.Pow(closeness, 2f));
                else scale = Mathf.Lerp(minScale, maxScale, closeness);
                planet.localScale = Vector3.one * scale;

                var group = planet.GetComponent<CanvasGroup>() ?? planet.gameObject.AddComponent<CanvasGroup>();
                group.alpha = Mathf.Lerp(1f, minAlpha, 1f - closeness);
            }
        }

        private void WrapIndex()
        {
            int count = planets.Count;
            if (count == 0) return;
            while (_selectedIndex < 0) _selectedIndex += count;
            while (_selectedIndex >= count) _selectedIndex -= count;
        }
        #endregion

        #region Button targets (referenced by name from the Planet Select UI prefab's UnityEvents; do not rename)
        public void ConfirmPlanet()
        {
            var content = ContentDatabase.PlanetsInOrder;
            int index = RoundedIndex;
            if (index >= content.Count)
            {
                Debug.LogError($"{name}: cannot confirm slot {index}, no planet defined for it");
                return;
            }
            RunState.Current.SelectedPlanet = content[index];
            transform.parent.gameObject.SetActive(false);
        }

        public void SetPlanet(RectTransform planet)
        {
            velocity = 0f;
            targetIndex = planets.IndexOf(planet);
            AutoSnap = true;
        }

        public void IndexPlanet(bool forward = true)
        {
            velocity = 0f;
            float from = AutoSnap ? targetIndex : TrueIndex;
            targetIndex = Mathf.Round(from + (forward ? 1f : -1f));
            AutoSnap = true;
        }
        #endregion

        #region Pointer input
        public void OnBeginDrag(PointerEventData eventData) => velocity = 0f;

        public void OnDrag(PointerEventData eventData) => SelectedIndex -= eventData.delta.x * dragSensitivity;

        public void OnEndDrag(PointerEventData eventData) => velocity = -eventData.delta.x * dragSensitivity * 10f;

        public void OnScroll(PointerEventData eventData) => velocity -= eventData.scrollDelta.y * scrollSensitivity;
        #endregion
    }
}
