using HoldYourGround.Content.Defs;
using HoldYourGround.Shared.Utilities;
using UnityEngine;

namespace HoldYourGround.Battle.Enemies;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public abstract class Enemy : MonoBehaviour
{
    // Tag on the drill ship prefab; enemies walk toward it when nothing else is in sight.
    private const string ShipTag = "Ship";
    // Parameters on every enemy animator controller (written by EnemyPrefabBuilder); do not rename.
    private static readonly int WalkingParam = Animator.StringToHash("IsWalking");
    private static readonly int AttackingParam = Animator.StringToHash("isAttacking");
    protected static readonly int AttackTrigger = Animator.StringToHash("Attack");
    // The vision cast spans the whole cave, so it runs a few times a second rather than every frame.
    private const float TargetSearchInterval = 0.2f;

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
    private Collider2D targetCollider;
    private float nextAttackTime;
    private float nextTargetSearchTime;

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
        // Staggered so a wave spawned on one frame doesn't cast its vision on the same frame forever after.
        nextTargetSearchTime = Random.value * TargetSearchInterval;
    }

    private void Start()
    {
        if (Stats == null)
            Debug.LogError($"{name}: spawned without Init(EnemyDef); stats will be missing");
        ship = GameObject.FindGameObjectWithTag(ShipTag);
        if (ship == null)
            Debug.LogError($"{name}: no object tagged '{ShipTag}' to attack");
    }

    private void Update()
    {
        if (Stats == null || ship == null) return;

        if (Time.time >= nextTargetSearchTime || CurrentTarget == null)
        {
            nextTargetSearchTime = Time.time + TargetSearchInterval;
            AcquireTarget();
        }

        float directionX = Mathf.Sign(CurrentTarget.transform.position.x - transform.position.x);
        sprite.flipX = directionX < 0f;

        if (IsWithinAttackRange())
        {
            Hold();
            Animator.SetBool(WalkingParam, false);
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + 1f / Stats.AttacksPerSecond;
                Attack();
            }
            return;
        }

        Animator.SetBool(AttackingParam, false);
        Animator.SetBool(WalkingParam, true);
        Advance(directionX);
    }

    #region Movement
    // Stop in place while attacking; walkers keep falling.
    protected virtual void Hold() => body.linearVelocity = new Vector2(0f, body.linearVelocity.y);

    // Walk toward the target, hopping over anything on the wall layer.
    protected virtual void Advance(float directionX)
    {
        bool isGrounded = GroundProbe2D.IsGrounded(BodyCollider, groundLayer, groundProbeDown, groundProbeThickness);
        float velocityY = isGrounded && GroundProbe2D.WallAhead(BodyCollider, directionX, wallLayer) ? Stats.JumpForce : body.linearVelocity.y;
        body.linearVelocity = new Vector2(directionX * Stats.Speed, velocityY);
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
        GameObject target = hit.collider != null ? hit.collider.gameObject : ship;
        if (target == CurrentTarget) return;
        CurrentTarget = target;
        targetCollider = hit.collider != null ? hit.collider : ship.GetComponent<Collider2D>();
    }

    // Aim and range checks use the current target's collider, cached when the target changes.
    protected Vector2 ClosestPointOnTarget(Vector2 from) =>
        targetCollider != null ? targetCollider.ClosestPoint(from) : (Vector2)CurrentTarget.transform.position;

    protected bool IsWithinAttackRange()
    {
        if (CurrentTarget == null) return false;
        return Vector2.Distance(transform.position, ClosestPointOnTarget(transform.position)) <= Stats.AttackRange;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        if (Stats == null) return;
        float directionX = Application.isPlaying && ship != null ? Mathf.Sign(ship.transform.position.x - transform.position.x) : 1f;
        Vector2 direction = Vector2.right * directionX;
        Vector2 origin = (Vector2)transform.position + Vector2.up * Stats.Vision.OffsetY + direction * 0.1f;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(origin + direction * 10f, new Vector3(Stats.Vision.Width, Stats.Vision.Height, 0f));
        Gizmos.DrawLine(origin, origin + direction * 20f);
    }
}
