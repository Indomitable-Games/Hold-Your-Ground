using UnityEngine;

public class MinerController : MonoBehaviour
{
    [Header("Selection")]
    public GameObject selectionHighlight;
    public bool isSelected = false;

    [Header("Movement")]
    public float walkSpeed = 2f;
    public float runSpeed = 4f;
    public float jumpForce = 5f;
    private Vector3 targetPosition;
    private bool hasTarget = false;

    [Header("Ground Check")]
    public LayerMask groundLayer;
    public float groundProbeDown = 0.2f;
    public float groundProbeThickness = 0.1f;

    [Header("Animator")]
    public Animator animator;
    public string velocityParam = "velocity"; // float parameter in Animator
    private bool isUnequipping = false;


    [Header("Combat")]
    public GameObject currentTarget;
    public float attackRange = 3f; // distance to start shooting
    private bool isEquipped = false;
    private bool isShooting = false;


    private bool isBuilding = false;
    private GameObject buildPrefab;
    private Vector3 buildLocation;


    private Rigidbody2D rb;
    private Collider2D col;
    private bool isGrounded;

    private int facingDirection = 1;


    private void Start()
    {
        if (selectionHighlight != null)
            selectionHighlight.SetActive(false);

        if (animator == null)
            animator = GetComponent<Animator>();

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        CheckGrounded();

        if (isBuilding)
        {
            // close enough to build?
            if (!hasTarget && Vector3.Distance(transform.position, buildLocation) < 0.2f)
            {
                Debug.Log("SHOULD BE IN RANGE TO BUILD");
                Instantiate(buildPrefab, buildLocation, Quaternion.identity);
                isBuilding = false;
            }
            else
            {
                HandleMovement();
            }
            return;
        }

        // Existing combat / movement logic
        if (currentTarget != null) HandleCombat();
        else HandleMovement();
    }



    private void HandleCombat()
    {
        if (currentTarget == null) return;

        // Calculate horizontal distance only
        float distanceX = currentTarget.transform.position.x - transform.position.x;

        // Move toward target if out of range
        if (Mathf.Abs(distanceX) > attackRange)
        {
            hasTarget = true;
            targetPosition = new Vector3(currentTarget.transform.position.x - Mathf.Sign(distanceX) * attackRange, transform.position.y, 0);
            
            HandleMovement(); // reuse movement & jump logic
            isEquipped = false;
            isShooting = false;
        }
        else
        {
            // In range, stop moving
            hasTarget = false;
            animator.SetFloat(velocityParam, 0f);

            // Equip pistol if not already
            if (!isEquipped)
            {
                EquipPistol();
                isEquipped = true;
                Debug.Log($"{name}: Equipped pistol");
            }

            // Shoot if equipped
            if (isEquipped && !isShooting)
            {
                isShooting = true;
                Debug.Log($"{name}: Shooting at {currentTarget.name}");
            }
        }

        // Flip to face target
        if (distanceX != 0)
            transform.localScale = new Vector3(Mathf.Sign(distanceX) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }



    #region Movement
    private void HandleMovement()
    {
        if (isUnequipping)
        {
            animator.SetFloat(velocityParam, 0f);
            return;
        }

        if (isEquipped)
            UnEquipPistol();
        if (!hasTarget)
        {
            animator.SetFloat(velocityParam, 0f);
            return; // Exit early, do not move
        }

        float directionX = targetPosition.x - transform.position.x;

        // Move only on X
        float moveStep = (Mathf.Abs(directionX) > 1f ? runSpeed : walkSpeed) * Time.deltaTime;
        transform.position += new Vector3(Mathf.Sign(directionX) * moveStep, 0f, 0f);


        // Flip sprite
        if (directionX != 0)
            transform.localScale = new Vector3(Mathf.Sign(directionX) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        // Set animator velocity
        float animVelocity = Mathf.Abs(directionX) > 0.1f ? (Mathf.Abs(directionX) > 1f ? 1f : 0.5f) : 0f;
        animator.SetFloat(velocityParam, animVelocity);

        // Stop moving when close
        if (Mathf.Abs(directionX) < 0.1f)
            hasTarget = false;

        // Jump if obstacle
        JumpIfNeeded(directionX);
    }


    private void JumpIfNeeded(float directionX)
    {
        if (!isGrounded || !hasTarget)
        {
            return;
        }
        float dir = Mathf.Sign(directionX);
        Vector2 forward = Vector2.right * dir;

        Bounds b = col ? col.bounds : new Bounds(transform.position, Vector3.one);
        Vector2 wallOrigin = new Vector2(dir > 0 ? b.max.x : b.min.x, b.center.y);
        Vector2 wallBoxSize = new Vector2(0.2f, b.size.y * 0.9f);

        RaycastHit2D wall = Physics2D.BoxCast(wallOrigin, wallBoxSize, 0f, forward, 0.1f, groundLayer);
        if (wall.collider)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void CheckGrounded()
    {
        if (!col) { isGrounded = false; return; }

        Bounds b = col.bounds;
        Vector2 probeOrigin = new Vector2(b.center.x, b.min.y);
        Vector2 boxSize = new Vector2(b.size.x * 0.9f, groundProbeThickness);

        RaycastHit2D hit = Physics2D.BoxCast(
            probeOrigin,
            boxSize,
            0f,
            Vector2.down,
            groundProbeDown,
            groundLayer
        );

        isGrounded = hit.collider != null;
    }
    #endregion

    #region RTS Functions

    /// <summary>
    /// let the unit know its been selected (for highlighting)
    /// </summary>
    /// <param name="selected"></param>
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionHighlight != null)
            selectionHighlight.SetActive(selected);
    }

    public void MoveTo(Vector3 position)
    {
        currentTarget = null;
        targetPosition = position;
        hasTarget = true;
    }

    public void StartBuilding(GameObject prefab, Vector3 location)
    {
        Debug.Log("Building");
        buildPrefab = prefab;
        buildLocation = location;
        isBuilding = true;

        // Move miner to build spot
        MoveTo(location);
    }
    public void SetTarget(GameObject target)
    {
        currentTarget = target;
        hasTarget = true;
    }
    #endregion

    int equipCnt = 0;

    private void EquipPistol()
    {
        equipCnt = 0;
        isEquipped = true;
        animator.SetTrigger("equipPistol");
    }

    private void UnEquipPistol()
    {
        equipCnt = 0;
        isUnequipping = true;
        isEquipped = false;
        isShooting = false;
        animator.SetTrigger("UnEquipPistol");
    }


    public void OnEquipAnimationFinsihed()
    {
        Debug.Log("test");
        equipCnt ++;
        if(equipCnt >= 2)
            isUnequipping = false;
    }


}
