using HoldYourGround.Content.Defs;

namespace HoldYourGround.Core;

public class ShipStats
{
    public float Speed { get; set; }
    public float TurnRadius { get; set; }
    public float TurnSpeed { get; set; }
    public int MaxFuel { get; set; }
    public int Fuel { get; set; }
    public int MaxSharpness { get; set; }
    public int Sharpness { get; set; }

    public ShipStats(ShipDef def)
    {
        Speed = def.Speed;
        TurnRadius = def.TurnRadius;
        TurnSpeed = def.TurnSpeed;
        MaxFuel = def.Fuel;
        Fuel = def.Fuel;
        MaxSharpness = def.Sharpness;
        Sharpness = def.Sharpness;
    }
}
