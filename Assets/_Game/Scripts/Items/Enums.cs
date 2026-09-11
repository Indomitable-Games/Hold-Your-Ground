using System;

namespace HoldYourGround.Items;

[Flags]
public enum GamePhase
{
    None = 0,
    Menu = 1,
    Mining = 2,
    Battle = 4,
}
