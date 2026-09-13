using System;
using UnityEngine;

namespace HoldYourGround.Shared.UI;

public class HudButtonConfig
{
    public Sprite Sprite { get; set; }
    public Color Color { get; set; } = Color.white;
    public Action OnClick { get; set; }
    // Polled every frame; null means always enabled.
    public Func<bool> Enabled { get; set; }
}
