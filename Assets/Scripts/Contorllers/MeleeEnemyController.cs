using UnityEngine;

public class MeleeEnemyController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float jumpForce = 5f;

    [Header("Combat")]
    public float attackRange = 1f;
    public int damage = 10;
    public float attackSpeed = 2f; // attacks per second

    [Header("Layers")]
    public LayerMask targetLayer;    // Miners + Defenses + Ship (MUST include Ship layer)
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    [Header("Vision (infinite distance)")]
    public float visionHeight = 6f;     // vertical tolerance of vision corridor
    public float visionOffsetY = 0f;    // shift corridor up/down
    public float visionWidth = 0.5f;    // thin corridor width

    [Header("Ground Check")]
    public float groundProbeDown = 0.2f;  // how far below feet to probe
    public float groundProbeThickness = 0.1f; // thin box just under feet

    private GameObject miningShip;     // final objective (tagged "Player")
    private GameObject currentTarget;  // dynamic target in front
    private Rigidbody2D rb;
    private Collider2D col;
    private Animator _animator;

    private bool isGrounded;
    private float nextAttackTime;

    void Start()
    {
        miningShip = GameObject.FindGameObjectWithTag("Player");
        if (!miningShip) Debug.LogError($"{name}: Mining ship with tag 'Player' not found. Ensure tag and scene object exist.");

        rb = GetComponent<Rigidbody2D>();
        if (!rb) Debug.LogError($"{name}: Missing Rigidbody2D.");

        col = GetComponent<Collider2D>();
        if (!col) Debug.LogError($"{name}: Missing Collider2D.");

        _animator = GetComponent<Animator>();
        if (!_animator) Debug.LogError($"{name}: Missing Animator.");
    }

    void Update()
    {
        // ALWAYS refresh grounded state before deciding to jump
        CheckGrounded();

        // Always re-acquire � dynamic targeting
        AcquireTarget();

        if (currentTarget != null && IsWithinAttackRange(currentTarget))
        {
            // stop horizontal movement while attacking
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            TryAttack(currentTarget);
        }
        else if (currentTarget != null)
        {
            _animator.SetBool("isAttacking", false);
            _animator.SetBool("IsWalking", true);

            MoveTowards(currentTarget.transform.position);
            JumpIfNeeded(); // now this works again because isGrounded is updated
        }
        else
        {
            Debug.Log($"{name}: No target � idle.");
        }
    }

    // ==== Targeting ====
    void AcquireTarget()
    {
        if (!miningShip)
        {
            miningShip = GameObject.FindGameObjectWithTag("Player");
            if (!miningShip)
            {
                Debug.LogError($"{name}: Could not reacquire mining ship (tag 'Player').");
                currentTarget = null;
                return;
            }
        }

        float dirX = Mathf.Sign(miningShip.transform.position.x - transform.position.x);
        Vector2 direction = Vector2.right * dirX;

        // small forward offset so we don�t immediately hit our own collider
        Vector2 origin = (Vector2)transform.position + Vector2.up * visionOffsetY + direction * 0.1f;
        Vector2 size = new Vector2(visionWidth, visionHeight);

        RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0f, direction, Mathf.Infinity, targetLayer);

        if (hit.collider != null)
        {
            currentTarget = hit.collider.gameObject;
        }
        else
        {
            currentTarget = miningShip;
        }
    }

    // ==== Movement ====
    void MoveTowards(Vector2 targetPos)
    {
        float dir = Mathf.Sign(targetPos.x - transform.position.x);
        rb.linearVelocity = new Vector2(dir * speed, rb.linearVelocity.y);
        //Debug.Log($"{name}: Moving {(dir > 0 ? "right" : "left")} toward {targetPos.x:F2} (vx={rb.linearVelocity.x:F2})");
    }

    void CheckGrounded()
    {
        if (!col) { isGrounded = false; return; }

        Bounds b = col.bounds;
        Vector2 probeOrigin = new Vector2(b.center.x, b.min.y);
        Vector2 boxSize = new Vector2(b.size.x * 0.9f, groundProbeThickness);

        // cast a thin box just below feet
        RaycastHit2D hit = Physics2D.BoxCast(
            probeOrigin,
            boxSize,
            0f,
            Vector2.down,
            groundProbeDown,
            groundLayer
        );

        bool wasGrounded = isGrounded;
        isGrounded = hit.collider != null;

        //if (isGrounded != wasGrounded)
            //Debug.Log($"{name}: Grounded = {isGrounded}");
    }

    void JumpIfNeeded()
    {
        if (!isGrounded) return;

        // look for a wall right in front to hop over
        float dir = Mathf.Sign((currentTarget ? currentTarget.transform.position.x : miningShip.transform.position.x) - transform.position.x);
        Vector2 forward = Vector2.right * dir;

        Bounds b = col ? col.bounds : new Bounds(transform.position, Vector3.one);
        Vector2 wallOrigin = new Vector2(dir > 0 ? b.max.x : b.min.x, b.center.y);
        Vector2 wallBoxSize = new Vector2(0.2f, b.size.y * 0.9f);

        RaycastHit2D wall = Physics2D.BoxCast(wallOrigin, wallBoxSize, 0f, forward, 0.1f, wallLayer);
        if (wall.collider)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false; // prevent immediate re-jump until we land
        }
    }

    // ==== Combat ====
    void TryAttack(GameObject target)
    {
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + (1f / attackSpeed);
            _animator.SetBool("IsWalking", false);
            _animator.SetTrigger("Attack");
            Debug.Log($"{name}: Attack started on {target.name}");
        }
    }

    // Call this with an Animation Event at the END of the attack anim
    public void DealDamage()
    {
        if (!currentTarget) return;

        Collider2D targetCol = currentTarget.GetComponent<Collider2D>();
        if (!targetCol) return;

        Vector2 closest = targetCol.ClosestPoint(transform.position);
        float dist = Vector2.Distance(transform.position, closest);

        if (dist <= attackRange)
        {
            Debug.Log($"{name}: Hit {currentTarget.name} for {damage} damage");
            // TODO: apply damage to target�s health component
        }
        else
        {
            Debug.Log($"{name}: Swing missed (dist {dist:F2} > range {attackRange:F2})");
        }
    }

    bool IsWithinAttackRange(GameObject target)
    {
        if (!target) return false;

        Collider2D c = target.GetComponent<Collider2D>();
        if (!c) return Vector2.Distance(transform.position, target.transform.position) <= attackRange;

        Vector2 p = c.ClosestPoint(transform.position);
        return Vector2.Distance(transform.position, p) <= attackRange;
    }

    // ==== Gizmos ====
    void OnDrawGizmosSelected()
    {
        // Vision corridor (draw finite preview)
        float dirX = 1f;
        if (Application.isPlaying && miningShip)
            dirX = Mathf.Sign(miningShip.transform.position.x - transform.position.x);

        Vector2 direction = Vector2.right * dirX;
        Vector2 origin = (Vector2)transform.position + Vector2.up * visionOffsetY + direction * 0.1f;
        Vector2 size = new Vector2(visionWidth, visionHeight);

        Gizmos.color = Color.red;
        // draw a long preview (20 units)
        Gizmos.DrawWireCube(origin + direction * 10f, new Vector3(size.x, size.y, 0f));
        Gizmos.DrawLine(origin, origin + direction * 20f);

        // Ground probe box
        if (GetComponent<Collider2D>())
        {
            Bounds b = GetComponent<Collider2D>().bounds;
            Vector2 probeOrigin = new Vector2(b.center.x, b.min.y);
            Vector2 boxSize = new Vector2(b.size.x * 0.9f, groundProbeThickness);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(probeOrigin + Vector2.down * groundProbeDown, new Vector3(boxSize.x, boxSize.y, 0f));
        }
    }
}
