// HUDController.cs
using Assets.Scripts.Handlers;
using Assets.Scripts.Objects;
using System.Collections.Generic;
using UnityEngine;
public class MiningHUDController : MonoBehaviour
{
    private Canvas canvas;

    public ResourceSlider Fuel;
    public ResourceSlider Sharpness;

    public void Init(
        List<HUDButtonConfig> defaultButtons,
        Canvas canvas)
    {
        Fuel.Init(100);
        Sharpness.Init(100);

        DynamicButtonHandler buttonHandler = gameObject.AddComponent<DynamicButtonHandler>();
        buttonHandler.Init(canvas);

        buttonHandler.SwapTo(defaultButtons, instant: true);
    }

}
