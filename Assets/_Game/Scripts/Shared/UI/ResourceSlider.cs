using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Shared.UI
{
    public class ResourceSlider : MonoBehaviour
    {
        [SerializeField] private Gradient sliderGradient;
        [SerializeField] private Image Icon;

        private Slider slider;
        private Image fillImage;

        public float Value => slider.value;

        public void Init(int max, int? current = null)
        {
            slider = gameObject.AddComponent<Slider>();
            slider.transition = Selectable.Transition.None;
            slider.minValue = 0;
            slider.direction = Slider.Direction.LeftToRight;

            var fillArea = new GameObject("Fill Area").AddComponent<RectTransform>();
            fillArea.SetParent(transform, false);
            fillArea.anchorMin = Vector2.zero;
            fillArea.anchorMax = Vector2.one;
            fillArea.sizeDelta = Vector2.zero;

            fillImage = new GameObject("Fill").AddComponent<Image>();
            fillImage.color = Color.white;
            fillImage.raycastTarget = false;
            var fillRect = fillImage.rectTransform;
            fillRect.SetParent(fillArea, false);
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;

            slider.targetGraphic = fillImage;
            slider.fillRect = fillRect;

            SetMax(max);
            Set(current ?? max);
        }

        public void SetMax(int max)
        {
            slider.maxValue = Mathf.Max(0, max);
            Set(slider.maxValue);
        }

        public void Set(float current)
        {
            slider.value = Mathf.Clamp(current, slider.minValue, slider.maxValue);
            fillImage.color = sliderGradient.Evaluate(slider.normalizedValue);
        }
    }
}
