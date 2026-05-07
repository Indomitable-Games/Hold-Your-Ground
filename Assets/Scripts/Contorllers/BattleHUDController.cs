// HUDController.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Objects;
using Assets.Scripts.Handlers;


public class BattleHUDController : MonoBehaviour
{
    private RTSController rts;

    public void Init(
        RTSController rtsController,
        List<HUDButtonConfig> defaultButtons,
        List<HUDButtonConfig> minerButtons,
        Canvas canvas)
    {
        rts = rtsController;

        DynamicButtonHandler buttonHandler = gameObject.AddComponent<DynamicButtonHandler>();
        buttonHandler.Init(canvas);

        // Subscribe AFTER init
        rts.OnUnitSelected += (unit) =>
        {
            buttonHandler.SwapTo(unit != null ? minerButtons : defaultButtons);
        };

        // Initial set
        buttonHandler.SwapTo(defaultButtons, instant: true);
    }


}
