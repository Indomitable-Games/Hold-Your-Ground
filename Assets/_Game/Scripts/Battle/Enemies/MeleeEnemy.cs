using HoldYourGround.Content.Defs;
using HoldYourGround.Shared.Utilities;
using UnityEngine;

namespace HoldYourGround.Battle.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
    public class MeleeEnemy : MonoBehaviour
    {
        private const string ShipTag = "Player";

        [Header("Layers")]
        // Miners, defenses and the ship; must include the ship's layer or the enemy never advances.
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask wallLayer;

        [Header("Ground Check")]
        [SerializeField] private float groundProbeDown = 0.2f;
        [SerializeField] private float groundProbeThickness = 0.1f;

        private EnemyDef stats;
        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private Animator animator;
        private GameObject ship;
        private GameObject currentTarget;
        private bool isGrounded;
        private float nextAttackTime;

        public void Init(EnemyDef stats) => this.stats = stats;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
            animator = GetComponent<Animator>();
        }

        private void Start()
        {
            if (stats == null)
                Debug.LogError($"{name}: spawned without Init(EnemyDef); stats will be missing");
            ship = GameObject.FindGameObjectWithTag(ShipTag);
            if (!ship)
                Debug.LogError($"{name}: no object tagged '{ShipTag}' to attack");
        }

        private void Update()
        {
            if (stats == null || !ship) return;

            isGrounded = GroundProbe2D.IsGrounded(bodyCollider, groundLayer, groundProbeDown, groundProbeThickness);
            AcquireTarget();

            if (IsWithinAttackRange(currentTarget))
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                TryAttack();
                return;
            }

            animator.SetBool("isAttacking", false);
            animator.SetBool("IsWalking", true);
            float directionX = Mathf.Sign(currentTarget.transform.position.x - transform.position.x);
            body.linearVelocity = new Vector2(directionX * stats.Speed, body.linearVelocity.y);

            if (isGrounded && GroundProbe2D.WallAhead(bodyCollider, directionX, wallLayer))
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, stats.JumpForce);
                isGrounded = false;
            }
        }

        private void AcquireTarget()
        {
            float directionX = Mathf.Sign(ship.transform.position.x - transform.position.x);
            Vector2 direction = Vector2.right * directionX;
            Vector2 origin = (Vector2)transform.position + Vector2.up * stats.Vision.OffsetY + direction * 0.1f;
            var size = new Vector2(stats.Vision.Width, stats.Vision.Height);

            RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, direction, Mathf.Infinity, targetLayer);
            currentTarget = hit.collider != null ? hit.collider.gameObject : ship;
        }

        #region Combat
        private void TryAttack()
        {
            if (Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + 1f / stats.AttacksPerSecond;
            animator.SetBool("IsWalking", false);
            animator.SetTrigger("Attack");
        }

        // Animation Event target at the end of the Attack clip (Art/Animations/Enemies/Zombie/Attack.anim); do not rename.
        public void DealDamage()
        {
            if (!IsWithinAttackRange(currentTarget)) return;
            // TODO: apply stats.Damage once targets have a health component.
        }

        private bool IsWithinAttackRange(GameObject target)
        {
            if (!target) return false;
            var targetCollider = target.GetComponent<Collider2D>();
            Vector2 closest = targetCollider ? targetCollider.ClosestPoint(transform.position) : (Vector2)target.transform.position;
            return Vector2.Distance(transform.position, closest) <= stats.AttackRange;
        }
        #endregion

        private void OnDrawGizmosSelected()
        {
            if (stats == null) return;
            float directionX = Application.isPlaying && ship ? Mathf.Sign(ship.transform.position.x - transform.position.x) : 1f;
            Vector2 direction = Vector2.right * directionX;
            Vector2 origin = (Vector2)transform.position + Vector2.up * stats.Vision.OffsetY + direction * 0.1f;

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(origin + direction * 10f, new Vector3(stats.Vision.Width, stats.Vision.Height, 0f));
            Gizmos.DrawLine(origin, origin + direction * 20f);
        }
    }
}
