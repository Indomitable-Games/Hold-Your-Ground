using System.Collections.Generic;
using HoldYourGround.Core;
using HoldYourGround.Shared.UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace HoldYourGround.Mining;

public class MiningHud : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("Fuel")] private ResourceSlider fuel;
    [SerializeField, FormerlySerializedAs("Sharpness")] private ResourceSlider sharpness;

    public void Init(Canvas canvas, Button buttonPrefab, List<HudButtonConfig> defaultButtons)
    {
        var ship = RunState.Current.Ship;
        if (fuel == null) Debug.LogError($"{name}: {nameof(fuel)} slider is not assigned");
        else fuel.Init(ship.MaxFuel, ship.Fuel);
        if (sharpness == null) Debug.LogError($"{name}: {nameof(sharpness)} slider is not assigned");
        else sharpness.Init(ship.MaxSharpness, ship.Sharpness);

        var buttons = gameObject.AddComponent<DynamicButtonBar>();
        buttons.Init(canvas, buttonPrefab);
        buttons.SwapTo(defaultButtons, instant: true);
    }
}
