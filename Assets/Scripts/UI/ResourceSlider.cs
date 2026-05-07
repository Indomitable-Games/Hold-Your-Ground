using UnityEngine;
using UnityEngine.UI;

public class ResourceSlider : MonoBehaviour
{
    private Slider slider;
    public Gradient sliderGradient;
    public Image Icon;
    private Image fillImage;


    public void Init(int maxAmount, int? currentAmount = null)
    {
        slider = gameObject.AddComponent<Slider>();
        slider.transition = Selectable.Transition.None; 
        slider.minValue = 0;

        GameObject fillAreaObject = new GameObject("Fill Area");
        RectTransform fillAreaRect = fillAreaObject.AddComponent<RectTransform>();
        fillAreaRect.SetParent(transform, false);
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = new Vector2(0f, 0f);
 
        GameObject fillObject = new GameObject("Fill");
        fillImage = fillObject.AddComponent<Image>();
        fillImage.color = Color.white;
        fillImage.raycastTarget = false;

        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.SetParent(fillAreaObject.transform, false);
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;

        
        slider.targetGraphic = fillImage;
        slider.fillRect = fillRect;
        slider.direction = Slider.Direction.LeftToRight;

        SetMaxResource(maxAmount);
        SetResource(currentAmount ?? maxAmount);
    }

    
    public void SetMaxResource(int maxAmount)
    {
        var safeValue = Mathf.Clamp(maxAmount, 0, float.MaxValue);

        slider.maxValue = safeValue;
        SetResource(safeValue);
    }

    public void SetResource(float currentAmount)
    {
        
        slider.value = Mathf.Clamp(currentAmount, slider.minValue, slider.maxValue);

        fillImage.color = sliderGradient.Evaluate(slider.normalizedValue);
    }


    public float GetResourceAmount() => slider.value;
}