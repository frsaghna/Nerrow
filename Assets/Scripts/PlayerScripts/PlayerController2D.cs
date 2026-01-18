using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class PlayerPushPull : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Animator animator;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float accelerationTime = 0.05f;

    [Header("Air Control")]
    public float airControlMultiplier = 0.1f;
    public float airAccelerationTime = 0.15f;

    [Header("Jump")]
    public float jumpForce = 5f;

    [Header("Ground")]
    public LayerMask groundLayer;

    [Header("Push / Pull")]
    public LayerMask grabbableLayer;
    public float grabRange = 1.5f;
    public float interactForce = 20f;
    public KeyCode grabKey = KeyCode.E;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip footstepClip;
    public AudioClip pushClip;
    public AudioClip pullClip;


    [Header("Monster Reset")]
    public Transform monster; // Drag the Monster Parent object here in the Inspector
    public float monsterOffsetDistance = 8f; // How far to the left the monster should be

    Rigidbody2D rb;
    CapsuleCollider2D capsuleCollider;
    Rigidbody2D grabbedBody;

    float inputX;
    float velocityXSmoothing;
    bool grounded;
    float lastDir = 1f;

    bool holding;
    bool isPulling;

    float coyoteTime = 0.15f;
    float coyoteCounter;

    float animGroundedTimer;
    const float animGroundedBuffer = 0.15f;
    float animBlockedTimer;
    const float animBlockedBuffer = 0.08f;

    Vector3 startPosition;
    public Transform lastCheckpoint;

    // -------------------- UNITY --------------------

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        capsuleCollider = GetComponent<CapsuleCollider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        inputX = Input.GetAxisRaw("Horizontal");

        if (inputX != 0 && !isPulling)
            lastDir = Mathf.Sign(inputX);

        if (spriteRenderer)
            spriteRenderer.flipX = lastDir < 0;

        GroundCheck();

        if (grounded)
            coyoteCounter = coyoteTime;
        else
            coyoteCounter -= Time.deltaTime;

        if (Input.GetButtonDown("Jump") && coyoteCounter > 0f)
            DoJump();

        if (Input.GetKeyDown(grabKey))
            TryGrab();

        if (Input.GetKeyUp(grabKey))
            Release();

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        HorizontalMovement();

        if (holding && grabbedBody)
            ApplyPushPullForce();
    }

    // -------------------- MOVING PLATFORM LOGIC --------------------

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Safety: Only parent if the platform is active and has the script
        if (collision.gameObject.activeInHierarchy && collision.gameObject.GetComponent<FloatingObject>() != null)
        {
            transform.SetParent(collision.transform);
        }
    }


    // -------------------- ANIMATION EVENTS --------------------

    public void Anim_Footstep()
    {
        if (!audioSource || !footstepClip || !grounded) return;

        audioSource.pitch = Random.Range(0.92f, 1.05f);
        audioSource.PlayOneShot(footstepClip);
    }

    public void Anim_Push()
    {
        if (!audioSource || !pushClip) return;
        audioSource.PlayOneShot(pushClip);
    }

    public void Anim_Pull()
    {
        if (!audioSource || !pullClip) return;
        audioSource.PlayOneShot(pullClip);
    }

    // -------------------- ANIMATION --------------------

    void UpdateAnimation()
    {
        if (!animator) return;

        animGroundedTimer = grounded
            ? animGroundedBuffer
            : animGroundedTimer - Time.deltaTime;

        bool animGrounded = animGroundedTimer > 0f;

        bool rawBlocked =
            animGrounded &&
            Mathf.Abs(inputX) > 0.1f &&
            IsBlockedInFront();

        animBlockedTimer = rawBlocked
            ? animBlockedBuffer
            : animBlockedTimer - Time.deltaTime;

        animator.SetFloat("Move", Mathf.Abs(inputX));
        animator.SetBool("Grounded", animGrounded);
        animator.SetBool("Blocked", animBlockedTimer > 0f);
        animator.SetBool("Pulling", isPulling);
    }

    bool IsBlockedInFront()
    {
        Vector2 origin = (Vector2)transform.position + capsuleCollider.offset;
        Vector2 dir = Vector2.right * lastDir;

        return Physics2D.Raycast(origin, dir, 0.6f, groundLayer | grabbableLayer);
    }

    // -------------------- MOVEMENT --------------------

    void GroundCheck()
    {
        grounded = false;

        // Check contact normals
        ContactPoint2D[] contacts = new ContactPoint2D[4];
        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if (Vector2.Dot(contacts[i].normal, Vector2.up) > 0.5f) // Lower threshold for slopes
            {
                grounded = true;
                break;
            }
        }

        // Capsule-aware ground raycast
        if (!grounded)
        {
            float radius = capsuleCollider.size.x * 0.5f;
            float halfHeight = capsuleCollider.size.y * 0.5f;
            Vector2 center = (Vector2)transform.position + capsuleCollider.offset;
            Vector2 bottomCenter = center + Vector2.down * (halfHeight - radius);

            // Cast from bottom of capsule
            RaycastHit2D hit = Physics2D.CircleCast(
                bottomCenter,
                radius * 0.95f, // Slightly smaller to avoid edge cases
                Vector2.down,
                0.1f, // Short distance
                groundLayer
            );

            if (hit.collider && Vector2.Dot(hit.normal, Vector2.up) > 0.5f)
                grounded = true;
        }
    }

    void HorizontalMovement()
    {
        float targetVx = inputX * moveSpeed;

        if (grounded)
        {
            float vx = Mathf.SmoothDamp(
                rb.linearVelocity.x,
                targetVx,
                ref velocityXSmoothing,
                accelerationTime
            );

            rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
        }
        else
        {
            float vx = Mathf.MoveTowards(
                rb.linearVelocity.x,
                targetVx,
                airControlMultiplier
            );

            rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
        }
    }

    void DoJump()
    {
        if (grabbedBody)
            Release();

        transform.SetParent(null);

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    // -------------------- PUSH / PULL --------------------

    void TryGrab()
    {
        Vector2 origin = (Vector2)transform.position + capsuleCollider.offset;
        Vector2 dir = Vector2.right * lastDir;

        RaycastHit2D hit = Physics2D.Raycast(origin, dir, grabRange, grabbableLayer);

        if (hit.collider && hit.rigidbody)
        {
            grabbedBody = hit.rigidbody;
            holding = true;
            isPulling = true;
        }
    }

    void Release()
    {
        holding = false;
        grabbedBody = null;
        isPulling = false;
    }

    void ApplyPushPullForce()
    {
        Vector2 target =
            (Vector2)transform.position +
            capsuleCollider.offset +
            Vector2.right * lastDir * 0.6f;

        Vector2 dir = (target - grabbedBody.position).normalized;
        grabbedBody.AddForce(dir * interactForce);

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x * 0.8f,
            rb.linearVelocity.y
        );
    }

    // -------------------- DEATH / CHECKPOINT --------------------

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            lastCheckpoint = other.transform;

            Checkpoint cp = other.GetComponent<Checkpoint>();
            if (cp != null)
                SaveManager.SaveCheckpoint(cp.checkpointId);
        }

        if (other.CompareTag("Hazard"))
            Die();
    }


    // --- UPDATED COLLISION EXIT ---
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Safety check: Only run if the object is active and not currently being destroyed/reset
        if (!gameObject.activeInHierarchy) return;

        if (transform.parent == collision.transform)
        {
            transform.SetParent(null);
        }
    }

    // --- UPDATED DIE FUNCTION ---
    void Die()
    {
        // 1. DETACH FIRST
        // We clear the parent before resetting any other objects to avoid the hierarchy conflict
        transform.SetParent(null);

        // 2. Reset objects
        var resettables = FindObjectsByType<ResettableObject>(FindObjectsSortMode.None);
        foreach (var obj in resettables) obj.ResetObject();

        var levers = FindObjectsByType<Lever>(FindObjectsSortMode.None);
        foreach (var lever in levers) lever.ResetObject();

        var floaters = FindObjectsByType<FloatingObject>(FindObjectsSortMode.None);
        foreach (var f in floaters) f.ResetObject();

        // 3. Teleport Player
        Vector3 targetPlayerPos = lastCheckpoint ? lastCheckpoint.position : startPosition;
        transform.position = targetPlayerPos;
        rb.linearVelocity = Vector2.zero;

        // 4. Teleport Monster (ONLY IF TRIGGERED)
        if (monster != null)
        {
            var controller = monster.GetComponent<TentacleBodyController>();

            // Only reset monster IF it was triggered before death
            if (controller != null && controller.HasBeenTriggered)
            {
                controller.ResetTrigger();
                controller.StopChaseBgm();

                Vector3 monsterResetPos =
                    targetPlayerPos + (Vector3.left * monsterOffsetDistance);

                monster.position = monsterResetPos;

                Rigidbody2D monsterRb = monster.GetComponent<Rigidbody2D>();
                if (monsterRb != null)
                    monsterRb.linearVelocity = Vector2.zero;
            }
        }

    }

    // -------------------- DEBUG --------------------

    void OnDrawGizmosSelected()
    {
        if (!capsuleCollider)
            capsuleCollider = GetComponent<CapsuleCollider2D>();

        // Grab raycast visualization
        Vector2 origin = (Vector2)transform.position + capsuleCollider.offset;
        Vector2 end = origin + Vector2.right * lastDir * grabRange;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origin, end);
        Gizmos.DrawWireSphere(end, 0.1f);

        // Ground check visualization (capsule-aware)
        if (capsuleCollider)
        {
            float radius = capsuleCollider.size.x * 0.5f;
            float halfHeight = capsuleCollider.size.y * 0.5f;
            Vector2 center = (Vector2)transform.position + capsuleCollider.offset;
            Vector2 bottomCenter = center + Vector2.down * (halfHeight - radius);
            Vector2 groundEnd = bottomCenter + Vector2.down * 0.1f;

            Gizmos.color = grounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(bottomCenter, radius * 0.95f);
            Gizmos.DrawLine(bottomCenter, groundEnd);
            Gizmos.DrawWireSphere(groundEnd, radius * 0.95f);
        }
    }
}