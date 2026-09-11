using HoldYourGround.Content.Defs;

namespace HoldYourGround.Content.Runtime;

public readonly struct PlanetBattle
{
    public int Depth { get; }
    public BattleDef Battle { get; }

    public PlanetBattle(int depth, BattleDef battle)
    {
        Depth = depth;
        Battle = battle;
    }
}
