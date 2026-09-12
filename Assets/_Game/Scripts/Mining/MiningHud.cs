using System.Collections.Generic;
using HoldYourGround.Core;
using HoldYourGround.Shared.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Mining
{
    public class MiningHud : MonoBehaviour
    {
        [SerializeField] private ResourceSlider Fuel;
        [SerializeField] private ResourceSlider Sharpness;

        public void Init(Canvas canvas, Button buttonPrefab, List<HudButtonConfig> defaultButtons)
        {
            var ship = RunState.Current.Ship;
            Fuel.Init(ship.MaxFuel, ship.Fuel);
            Sharpness.Init(ship.MaxSharpness, ship.Sharpness);

            var buttons = gameObject.AddComponent<DynamicButtonBar>();
            buttons.Init(canvas, buttonPrefab);
            buttons.SwapTo(defaultButtons, instant: true);
        }
    }
}
