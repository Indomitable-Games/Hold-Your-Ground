using UnityEngine;

namespace HoldYourGround.Battle.RTS
{
    // Aims the finished turret at the nearest enemy. Firing is not wired up yet.
    [RequireComponent(typeof(Buildable), typeof(SpriteRenderer))]
    public class TurretTracker : MonoBehaviour
    {
        // TODO: range and turn speed belong on the turret's item behaviour once buildables come from the loadout.
        [SerializeField] private float range = 12f;
        [SerializeField] private float turnDegreesPerSecond = 240f;
        [SerializeField] private LayerMask enemyLayer;

        private Buildable buildable;
        private SpriteRenderer spriteRenderer;
        private readonly Collider2D[] hits = new Collider2D[32];
        private float aimAngle;

        private void Awake()
        {
            buildable = GetComponent<Buildable>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (!buildable.IsBuilt) return;

            Transform target = NearestEnemy();
            if (!target) return;

            Vector2 direction = target.position - transform.position;
            // The art points right; flip for the left half so the barrel never rotates through the base.
            bool facingLeft = direction.x < 0f;
            spriteRenderer.flipX = facingLeft;
            float pitch = Mathf.Atan2(direction.y, Mathf.Abs(direction.x)) * Mathf.Rad2Deg;
            float wanted = facingLeft ? -pitch : pitch;
            aimAngle = Mathf.MoveTowardsAngle(aimAngle, wanted, turnDegreesPerSecond * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(0f, 0f, aimAngle);
        }

        private Transform NearestEnemy()
        {
            int count = Physics2D.OverlapCircle(transform.position, range, new ContactFilter2D { useLayerMask = true, layerMask = enemyLayer }, hits);
            Transform nearest = null;
            float nearestSqr = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                float sqr = (hits[i].transform.position - transform.position).sqrMagnitude;
                if (sqr >= nearestSqr) continue;
                nearest = hits[i].transform;
                nearestSqr = sqr;
            }
            return nearest;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
