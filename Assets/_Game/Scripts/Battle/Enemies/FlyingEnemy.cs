using UnityEngine;

namespace HoldYourGround.Battle.Enemies;

// Rigidbody2D gravity scale is 0 on the prefab; flight is pure velocity steering.
public class FlyingEnemy : ShooterEnemy
{
    [Header("Flight")]
    // How far ahead to look for rock before steering around it instead of pushing into it.
    [SerializeField] private float obstacleProbe = 1f;

    // Up or down while steering around rock, zero otherwise. Kept until the way is clear, or it would bob in place.
    private Vector2 detour;

    protected override void Hold() => SetVelocity(Vector2.zero);

    protected override void Advance(float directionX)
    {
        if (Stats.Flight == null)
        {
            Debug.LogError($"{name}: enemy '{Stats.Id}' has no 'flight' in its JSON but spawned as a {nameof(FlyingEnemy)}");
            SetVelocity(Vector2.zero);
            return;
        }

        Vector2 hoverPoint = ClosestPointOnTarget(transform.position) + Vector2.up * Stats.Flight.HoverHeight;
        Vector2 direction = (hoverPoint - (Vector2)transform.position).normalized;

        if (!IsBlocked(direction))
        {
            detour = Vector2.zero;
        }
        else
        {
            if (detour == Vector2.zero) detour = Vector2.up;
            if (IsBlocked(detour)) detour = -detour;
            direction = detour;
        }

        SetVelocity(direction * Stats.Speed);
    }

    private bool IsBlocked(Vector2 direction)
    {
        Bounds bounds = BodyCollider.bounds;
        return Physics2D.BoxCast(bounds.center, bounds.size * 0.9f, 0f, direction, obstacleProbe, GroundLayer).collider;
    }
}
