using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TentacleBodyController : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Ranges")]
    public float detectRadius = 14f;
    public float killRadius = 3f;
    public float preferredDistance = 6f;

    [Header("Movement")]
    public float creepSpeed = 1.2f;
    public float maxSpeed = 3.5f;
    public float acceleration = 6f;
    public float driftStrength = 0.6f;

    [Header("Attack")]
    public float killLungeSpeed = 10f;

    [Header("Obstacle Avoidance")]
    public float wallRepulsionDist = 2f;
    public float repulsionStrength = 5f;
    public LayerMask wallLayer;

    [Header("Tunnel Navigation")]
    public float wallDetectionRange = 4f;
    public float avoidanceStrength = 10f;
    public LayerMask caveLayer;

    [Header("Audio")]
    public AudioSource chaseBgm;
    private bool bgmPlaying = false;


    private bool hasBeenTriggered = false;

    // This allows other scripts to check if the monster is active
    public bool HasBeenTriggered => hasBeenTriggered;

    // Add this to your Start() or Awake() so it resets if the game restarts
    public void ResetTrigger() => hasBeenTriggered = false;

    Rigidbody2D rb;
    Vector2 noiseSeed;

    enum State { Idle, Follow, Kill }
    State state;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Start()
    {
        noiseSeed = Random.insideUnitCircle * 10f;
    }

    void FixedUpdate()
    {
        float dist = Vector2.Distance(rb.position, player.position);

        if (dist <= killRadius)
            state = State.Kill;

        else if (dist <= detectRadius)
        {
            state = State.Follow;

            if (!hasBeenTriggered)
            {
                hasBeenTriggered = true;
                StartChaseBgm();
            }
        }


        else
            state = State.Idle;

        ApplyWallRepulsion();

        switch (state)
        {
            case State.Idle:
                Idle();
                break;

            case State.Follow:
                Follow(dist);
                break;

            case State.Kill:
                Kill();
                break;
        }
    }

    void Idle()
    {
        rb.linearVelocity = Vector2.Lerp(
            rb.linearVelocity,
            Vector2.zero,
            Time.fixedDeltaTime * 3f
        );
    }

    void Follow(float distance)
    {
        Vector2 toPlayer = (player.position - transform.position).normalized;
        Vector2 avoidanceVector = Vector2.zero;

        // Detect Floor and Ceiling
        RaycastHit2D hitUp = Physics2D.Raycast(transform.position, Vector2.up, wallDetectionRange, caveLayer);
        RaycastHit2D hitDown = Physics2D.Raycast(transform.position, Vector2.down, wallDetectionRange, caveLayer);

        // CASE A: Both Ceiling and Floor (Tight Tunnel) -> Stay in the middle
        if (hitUp.collider != null && hitDown.collider != null)
        {
            float midPointY = (hitUp.point.y + hitDown.point.y) / 2f;
            float verticalOffset = midPointY - transform.position.y;
            avoidanceVector.y = verticalOffset;
        }
        // CASE B: Only Floor -> Stay 'preferredDistance' above it
        else if (hitDown.collider != null)
        {
            float targetY = hitDown.point.y + (wallDetectionRange * 0.5f);
            avoidanceVector.y = targetY - transform.position.y;
        }
        // CASE C: Only Ceiling -> Stay 'preferredDistance' below it
        else if (hitUp.collider != null)
        {
            float targetY = hitUp.point.y - (wallDetectionRange * 0.5f);
            avoidanceVector.y = targetY - transform.position.y;
        }

        // Combine forces: toPlayer is our main goal, avoidance is our vertical correction
        // We multiply avoidance by a smoothing factor so it doesn't "snap"
        Vector2 desiredDir = (toPlayer + (avoidanceVector * 0.8f)).normalized;

        // --- Movement Execution ---
        float distanceFactor = Mathf.Clamp((distance - preferredDistance) / 5f, -0.5f, 1f);

        // Perlin Noise for organic "wobble"
        float nX = Mathf.PerlinNoise(Time.time * 0.5f + noiseSeed.x, 0f) - 0.5f;
        float nY = Mathf.PerlinNoise(0f, Time.time * 0.5f + noiseSeed.y) - 0.5f;
        Vector2 drift = new Vector2(nX, nY) * driftStrength;

        Vector2 desiredVelocity = (desiredDir + drift).normalized * creepSpeed * distanceFactor;

        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, desiredVelocity, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxSpeed);


    }
    void Kill()
    {
        Vector2 dir = (player.position - transform.position).normalized;

        // Sudden velocity spike → tentacles react automatically
        rb.linearVelocity = dir * killLungeSpeed;

        // Optional: player death logic here
        // Destroy(player.gameObject);
    }


    void ApplyWallRepulsion()
    {
        // Check in 4 directions (Up, Down, Left, Right)
        Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        foreach (Vector2 dir in directions)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, wallRepulsionDist, wallLayer);
            if (hit.collider != null)
            {
                // Calculate force: stronger force the closer it gets to the wall
                float forceMagnitude = (1f - (hit.distance / wallRepulsionDist)) * repulsionStrength;
                rb.AddForce(-dir * forceMagnitude, ForceMode2D.Force);
            }
        }
    }



    void StartChaseBgm()
    {
        if (chaseBgm != null && !bgmPlaying)
        {
            chaseBgm.Play();
            bgmPlaying = true;
        }
    }

    public void StopChaseBgm()
    {
        if (chaseBgm != null)
        {
            chaseBgm.Stop();
            bgmPlaying = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, killRadius);
    }
}
