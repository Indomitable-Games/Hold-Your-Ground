using UnityEngine;

namespace HoldYourGround.Battle.RTS;

public readonly struct Placement
{
    public Vector3 WorldPosition { get; }
    public bool CanBuild { get; }
    // The base a mounted structure snapped to; null for ground placement.
    public Buildable Mount { get; }

    public Placement(Vector3 worldPosition, bool canBuild, Buildable mount = null)
    {
        WorldPosition = worldPosition;
        CanBuild = canBuild;
        Mount = mount;
    }
}
