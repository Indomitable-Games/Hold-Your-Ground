using HoldYourGround.Content;
using HoldYourGround.Content.Defs;
using HoldYourGround.Shared.Utilities;
using UnityEngine;

namespace HoldYourGround.Battle.RTS;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
public class MinerUnit : MonoBehaviour
{
    private const float ArriveDistance = 0.1f;
    private const float RunDistance = 1f;
    // Animator parameters on Miner.controller (Idle -> PlaceBlock trigger, Idle <-> Fixing bool); do not rename.
    public const string BuildTrigger = "build";
    public const string FixingParam = "fixing";
    private static readonly int BuildTriggerHash = Animator.StringToHash(BuildTrigger);
    private static readonly int FixingParamHash = Animator.StringToHash(FixingParam);
    private static readonly int EquipPistolTrigger = Animator.StringToHash("equipPistol");
    private static readonly int UnequipPistolTrigger = Animator.StringToHash("UnEquipPistol");
    private static readonly int VelocityParam = Animator.StringToHash("velocity");
    // How close the miner stands to a structure while working on it.
    private const float WorkDistance = 1.2f;

    [Header("Selection")]
    [SerializeField] private GameObject selectionHighlight;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundProbeDown = 0.2f;
    [SerializeField] private float groundProbeThickness = 0.1f;

    private MinerDef stats;
    private Animator animator;
    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private bool isGrounded;

    private Vector3 targetPosition;
    private bool hasTarget;
    private GameObject attackTarget;

    private bool isEquipped;

    private GameObject buildPrefab;
    private Vector3 buildLocation;
    private Buildable buildMount;
    private bool isBuilding;
    private bool isPlacing;
    private Buildable construction;

    public bool IsSelected { get; private set; }

    private void Awake()
    {
        stats = ContentDatabase.Settings.Miner;
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        if (selectionHighlight != null) selectionHighlight.SetActive(false);
    }

    private void Update()
    {
        isGrounded = GroundProbe2D.IsGrounded(bodyCollider, groundLayer, groundProbeDown, groundProbeThickness);

        if (isBuilding)
        {
            // Movement is X-only, so arrival is too; the build spot sits on the floor line.
            if (isPlacing)
                Halt();
            else if (hasTarget)
                Move();
            else if (construction != null)
                Construct();
            else
                StartPlacing();
            return;
        }

        if (attackTarget != null) Fight();
        else Move();
    }

    #region RTS commands
    public void SetSelected(bool selected)
    {
        IsSelected = selected;
        if (selectionHighlight != null)
            selectionHighlight.SetActive(selected);
    }

    public void MoveTo(Vector3 position)
    {
        StopBuilding();
        attackTarget = null;
        targetPosition = position;
        hasTarget = true;
    }

    public void SetTarget(GameObject target)
    {
        StopBuilding();
        attackTarget = target;
        hasTarget = true;
    }

    /// <param name="mount">The finished base a turret goes on; null for anything placed on the ground.</param>
    public void StartBuilding(GameObject prefab, Vector3 location, Buildable mount = null)
    {
        MoveTo(WorkSpotBeside(location));
        buildPrefab = prefab;
        buildLocation = location;
        buildMount = mount;
        isBuilding = true;
    }

    // Pick up an unfinished structure where it was left; progress lives on the Buildable.
    public void ResumeBuilding(Buildable buildable)
    {
        MoveTo(WorkSpotBeside(buildable.transform.position));
        construction = buildable;
        isBuilding = true;
    }

    private Vector3 WorkSpotBeside(Vector3 structure)
    {
        float side = Mathf.Sign(transform.position.x - structure.x);
        return new Vector3(structure.x + side * WorkDistance, transform.position.y, transform.position.z);
    }
    #endregion

    #region Building
    private void StartPlacing()
    {
        isPlacing = true;
        Face(buildLocation.x - transform.position.x);
        Halt();
        animator.SetTrigger(BuildTriggerHash);
    }

    // Animation Event target on the last frame of PlaceBlock.anim (the cube touches the ground); do not rename.
    public void PlaceBuilding()
    {
        if (!isPlacing) return;
        isPlacing = false;
        if (buildMount != null && !buildMount.AcceptsMount)
        {
            // Someone else got there first, or the base went away while we walked over.
            StopBuilding();
            return;
        }
        construction = Instantiate(buildPrefab, buildLocation, Quaternion.identity).GetComponent<Buildable>();
        if (construction == null)
        {
            Debug.LogError($"{name}: build prefab '{buildPrefab.name}' has no {nameof(Buildable)}");
            isBuilding = false;
            return;
        }
        if (buildMount != null)
            buildMount.Mount(construction);
    }

    private void Construct()
    {
        Halt();
        animator.SetBool(FixingParamHash, true);
        Face(construction.transform.position.x - transform.position.x);
        construction.AdvanceBuild(Time.deltaTime);
        if (construction.IsBuilt)
            StopBuilding();
    }

    // Any new order interrupts the work; the structure keeps whatever progress it has.
    private void StopBuilding()
    {
        animator.SetBool(FixingParamHash, false);
        isBuilding = false;
        isPlacing = false;
        construction = null;
        buildMount = null;
    }
    #endregion

    #region Combat
    private void Fight()
    {
        float distanceX = attackTarget.transform.position.x - transform.position.x;
        if (Mathf.Abs(distanceX) > stats.AttackRange)
        {
            hasTarget = true;
            targetPosition = new Vector3(attackTarget.transform.position.x - Mathf.Sign(distanceX) * stats.AttackRange, transform.position.y, 0f);
            Move();
        }
        else
        {
            hasTarget = false;
            Halt();
            if (!isEquipped)
            {
                isEquipped = true;
                animator.SetTrigger(EquipPistolTrigger);
            }
            // TODO: fire at attackTarget once projectiles/health exist.
        }

        if (distanceX != 0f)
            Face(distanceX);
    }
    #endregion

    #region Movement
    private void Move()
    {
        if (isEquipped)
        {
            isEquipped = false;
            animator.SetTrigger(UnequipPistolTrigger);
        }
        if (!hasTarget)
        {
            Halt();
            return;
        }

        float directionX = targetPosition.x - transform.position.x;
        if (Mathf.Abs(directionX) < ArriveDistance)
        {
            hasTarget = false;
            Halt();
            return;
        }

        bool running = Mathf.Abs(directionX) > RunDistance;
        float speed = running ? stats.RunSpeed : stats.WalkSpeed;
        Face(directionX);
        animator.SetFloat(VelocityParam, running ? 1f : 0.5f);

        // Driven through the body, not the transform, so rock pushes back instead of being tunnelled into and interpolation stays smooth.
        // The last step is capped so a run never overshoots the spot it was sent to.
        float velocityX = Mathf.Sign(directionX) * Mathf.Min(speed, Mathf.Abs(directionX) / Time.fixedDeltaTime);
        float velocityY = isGrounded && GroundProbe2D.WallAhead(bodyCollider, Mathf.Sign(directionX), groundLayer) ? stats.JumpForce : body.linearVelocity.y;
        body.linearVelocity = new Vector2(velocityX, velocityY);
    }

    private void Halt()
    {
        body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        animator.SetFloat(VelocityParam, 0f);
    }

    private void Face(float directionX)
    {
        Vector3 scale = transform.localScale;
        transform.localScale = new Vector3(Mathf.Sign(directionX) * Mathf.Abs(scale.x), scale.y, scale.z);
    }
    #endregion
}
