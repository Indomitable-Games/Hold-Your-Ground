using UnityEngine;

namespace HoldYourGround.Battle.Enemies
{
    // Rigidbody2D gravity scale is 0 on the prefab; flight is pure velocity steering.
    public class FlyingEnemy : ShooterEnemy
    {
        [Header("Flight")]
        // How far ahead to look for rock before climbing over it instead of pushing into it.
        [SerializeField] private float obstacleProbe = 1f;

        protected override void Hold() => SetVelocity(Vector2.zero);

        protected override void Advance(float directionX)
        {
            if (Stats.Flight == null)
            {
                Debug.LogError($"{name}: enemy '{Stats.Id}' has no 'flight' in its JSON but spawned as a {nameof(FlyingEnemy)}");
                SetVelocity(Vector2.zero);
                return;
            }

            Vector2 hoverPoint = ClosestPointOn(CurrentTarget, transform.position) + Vector2.up * Stats.Flight.HoverHeight;
            Vector2 direction = (hoverPoint - (Vector2)transform.position).normalized;

            Bounds bounds = BodyCollider.bounds;
            bool blocked = Physics2D.BoxCast(bounds.center, bounds.size * 0.9f, 0f, direction, obstacleProbe, GroundLayer).collider;
            if (blocked)
                direction = Vector2.up;

            SetVelocity(direction * Stats.Speed);
        }
    }
}
