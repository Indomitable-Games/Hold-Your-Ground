using UnityEngine;

namespace HoldYourGround.Battle.RTS;

public readonly struct Placement
{
    public Vector3 WorldPosition { get; }
    public bool CanBuild { get; }

    public Placement(Vector3 worldPosition, bool canBuild)
    {
        WorldPosition = worldPosition;
        CanBuild = canBuild;
    }
}
