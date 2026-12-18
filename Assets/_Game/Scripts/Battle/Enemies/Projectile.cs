using UnityEngine;
using UnityEngine.Pool;

namespace HoldYourGround.Battle.Enemies;

[RequireComponent(typeof(SpriteRenderer))]
public class Projectile : MonoBehaviour
{
    private IObjectPool<Projectile> pool;
    // Tracked here rather than read back from the transform: the shot is parented to its shooter,
    // and must not be dragged along when the shooter moves.
    private Vector2 position;
    private Vector2 velocity;
    private int damage;
    private LayerMask hitMask;
    private float expiresAt;

    public void SetPool(IObjectPool<Projectile> pool) => this.pool = pool;

    /// <param name="hitMask">Everything that stops the shot: targets and ground.</param>
    public void Launch(Vector2 from, Vector2 velocity, int damage, LayerMask hitMask, float lifetime)
    {
        position = from;
        this.velocity = velocity;
        this.damage = damage;
        this.hitMask = hitMask;
        expiresAt = Time.time + lifetime;
        // The spit sprite is drawn pointing down; turn it to point along its path.
        transform.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.down, velocity)));
    }

    private void Update()
    {
        if (Time.time >= expiresAt)
        {
            Finish();
            return;
        }

        Vector2 step = velocity * Time.deltaTime;
        // Ray-stepped instead of a collider so a fast shot can't tunnel through a thin wall.
        RaycastHit2D hit = Physics2D.Raycast(position, step.normalized, step.magnitude, hitMask);
        if (hit.collider != null)
        {
            // TODO: apply damage to hit.collider once targets have a health component.
            Finish();
            return;
        }

        position += step;
        transform.position = position;
    }

    private void Finish()
    {
        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }
}
