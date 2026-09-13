using HoldYourGround.Content.Defs;
using HoldYourGround.Shared.Utilities;
using UnityEngine;

namespace HoldYourGround.Battle.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class Enemy : MonoBehaviour
    {
        private const string ShipTag = "Ship";

        [Header("Layers")]
        // Miners, defenses and the ship; must include the ship's layer or the enemy never advances.
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask wallLayer;

        [Header("Ground Check")]
        [SerializeField] private float groundProbeDown = 0.2f;
        [SerializeField] private float groundProbeThickness = 0.1f;

        private Rigidbody2D body;
        private SpriteRenderer sprite;
        private GameObject ship;
        private bool isGrounded;
        private float nextAttackTime;

        protected EnemyDef Stats { get; private set; }
        protected Animator Animator { get; private set; }
        protected Collider2D BodyCollider { get; private set; }
        protected GameObject CurrentTarget { get; private set; }
        protected LayerMask TargetLayer => targetLayer;
        protected LayerMask GroundLayer => groundLayer;
        // The art faces right; the renderer is flipped to face the target.
        protected float FacingX => sprite.flipX ? -1f : 1f;

        public void Init(EnemyDef stats) => Stats = stats;

        protected virtual void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            BodyCollider = GetComponent<Collider2D>();
            sprite = GetComponent<SpriteRenderer>();
            Animator = GetComponent<Animator>();
        }

        private void Start()
        {
            if (Stats == null)
                Debug.LogError($"{name}: spawned without Init(EnemyDef); stats will be missing");
            ship = GameObject.FindGameObjectWithTag(ShipTag);
            if (!ship)
                Debug.LogError($"{name}: no object tagged '{ShipTag}' to attack");
        }

        private void Update()
        {
            if (Stats == null || !ship) return;

            AcquireTarget();

            float directionX = Mathf.Sign(CurrentTarget.transform.position.x - transform.position.x);
            sprite.flipX = directionX < 0f;

            if (IsWithinAttackRange(CurrentTarget))
            {
                Hold();
                Animator.SetBool("IsWalking", false);
                if (Time.time >= nextAttackTime)
                {
                    nextAttackTime = Time.time + 1f / Stats.AttacksPerSecond;
                    Attack();
                }
                return;
            }

            Animator.SetBool("isAttacking", false);
            Animator.SetBool("IsWalking", true);
            Advance(directionX);
        }

        #region Movement
        // Stop in place while attacking; walkers keep falling.
        protected virtual void Hold() => body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

        // Walk toward the target, hopping over anything on the wall layer.
        protected virtual void Advance(float directionX)
        {
            isGrounded = GroundProbe2D.IsGrounded(BodyCollider, groundLayer, groundProbeDown, groundProbeThickness);
            body.linearVelocity = new Vector2(directionX * Stats.Speed, body.linearVelocity.y);

            if (isGrounded && GroundProbe2D.WallAhead(BodyCollider, directionX, wallLayer))
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, Stats.JumpForce);
                isGrounded = false;
            }
        }

        protected void SetVelocity(Vector2 velocity) => body.linearVelocity = velocity;
        #endregion

        // Called once per attack cooldown while the current target is within Stats.AttackRange.
        protected abstract void Attack();

        private void AcquireTarget()
        {
            float directionX = Mathf.Sign(ship.transform.position.x - transform.position.x);
            Vector2 direction = Vector2.right * directionX;
            Vector2 origin = (Vector2)transform.position + Vector2.up * Stats.Vision.OffsetY + direction * 0.1f;
            var size = new Vector2(Stats.Vision.Width, Stats.Vision.Height);

            RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, direction, Mathf.Infinity, targetLayer);
            CurrentTarget = hit.collider != null ? hit.collider.gameObject : ship;
        }

        protected static Vector2 ClosestPointOn(GameObject target, Vector2 from)
        {
            var targetCollider = target.GetComponent<Collider2D>();
            return targetCollider ? targetCollider.ClosestPoint(from) : (Vector2)target.transform.position;
        }

        protected bool IsWithinAttackRange(GameObject target)
        {
            if (!target) return false;
            return Vector2.Distance(transform.position, ClosestPointOn(target, transform.position)) <= Stats.AttackRange;
        }

        protected virtual void OnDrawGizmosSelected()
        {
            if (Stats == null) return;
            float directionX = Application.isPlaying && ship ? Mathf.Sign(ship.transform.position.x - transform.position.x) : 1f;
            Vector2 direction = Vector2.right * directionX;
            Vector2 origin = (Vector2)transform.position + Vector2.up * Stats.Vision.OffsetY + direction * 0.1f;

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(origin + direction * 10f, new Vector3(Stats.Vision.Width, Stats.Vision.Height, 0f));
            Gizmos.DrawLine(origin, origin + direction * 20f);
        }
    }
}
