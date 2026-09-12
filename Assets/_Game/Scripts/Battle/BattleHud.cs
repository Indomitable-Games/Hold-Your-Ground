using System.Collections.Generic;
using HoldYourGround.Battle.RTS;
using HoldYourGround.Shared.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HoldYourGround.Battle
{
    public class BattleHud : MonoBehaviour
    {
        public void Init(Canvas canvas, Button buttonPrefab, RtsCommander commander, List<HudButtonConfig> defaultButtons, List<HudButtonConfig> minerButtons)
        {
            var buttons = gameObject.AddComponent<DynamicButtonBar>();
            buttons.Init(canvas, buttonPrefab);
            commander.SelectionChanged += unit => buttons.SwapTo(unit != null ? minerButtons : defaultButtons);
            buttons.SwapTo(defaultButtons, instant: true);
        }
    }
}
