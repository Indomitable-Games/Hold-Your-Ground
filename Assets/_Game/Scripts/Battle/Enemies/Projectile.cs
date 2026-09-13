using UnityEngine;

namespace HoldYourGround.Battle.Enemies
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class Projectile : MonoBehaviour
    {
        private Vector2 velocity;
        private int damage;
        private LayerMask hitMask;
        private float expiresAt;

        /// <param name="hitMask">Everything that stops the shot: targets and ground.</param>
        public void Init(Vector2 velocity, int damage, LayerMask hitMask, float lifetime)
        {
            this.velocity = velocity;
            this.damage = damage;
            this.hitMask = hitMask;
            expiresAt = Time.time + lifetime;
            // The spit sprite is drawn pointing down; turn it to point along its path.
            transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.down, velocity));
        }

        private void FixedUpdate()
        {
            if (Time.time >= expiresAt)
            {
                Destroy(gameObject);
                return;
            }

            Vector2 from = transform.position;
            Vector2 step = velocity * Time.fixedDeltaTime;
            // Ray-stepped instead of a collider so a fast shot can't tunnel through a thin wall.
            RaycastHit2D hit = Physics2D.Raycast(from, step.normalized, step.magnitude, hitMask);
            if (hit.collider)
            {
                transform.position = hit.point;
                // TODO: apply damage to hit.collider once targets have a health component.
                Destroy(gameObject);
                return;
            }

            transform.position = from + step;
        }
    }
}
