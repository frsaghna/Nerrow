using UnityEngine;

public class TentacleRetractShoot : MonoBehaviour
{
    private float lastChosenAngle; // Stores the angle of the last successful hit
    [Header("References")]
    public Transform body;
    private LineRenderer line;
    private Rigidbody2D bodyRb;
    private Vector2 lastBodyPos;

    [Header("Search/Sectors")]
    public LayerMask terrainLayer;
    public float maxReach = 7f; // Increased for cave depth
    public float minReach = 1.5f;
    public float angleArc = 220f; // Wide arc for floors + ceilings
    public int rayCount = 20;     // More rays for better accuracy in wide arcs

    [Header("Prediction")]
    public float predictionTime = 0.3f; // How far to "reach" ahead (seconds)
    private float currentMovementAngle = 0f;

    [Header("Retract/Shoot Settings")]
    public float stepDistance = 3f;   
    public float stepDuration = 0.15f; // Faster strike for "shooting" feel
    [Range(0, 1)]
    public float retractSharpness = 0.5f;

    private Vector2 currentFootPosition;
    private Vector2 oldFootPosition;
    private Vector2 lockedTarget;
    private float stepProgress = 1f;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        bodyRb = body.GetComponent<Rigidbody2D>();
        lastBodyPos = body.position;
    }

    void Start()
    {
        currentFootPosition = (Vector2)body.position + Vector2.down * minReach;
        lockedTarget = currentFootPosition;
    }

    void Update()
    {
        UpdateMovementAngle();

        float distToBody = Vector2.Distance(body.position, currentFootPosition);

        if (stepProgress >= 1f)
        {
            // Trigger a new step if we are too far or too close
            if (distToBody > stepDistance || distToBody < minReach)
            {
                Vector2 bestPoint = FindBestPointInSector();

                if (bestPoint != Vector2.zero && Vector2.Distance(bestPoint, currentFootPosition) > 0.5f)
                {
                    StartStep(bestPoint);
                }
            }
        }

        HandleStepAnimation();
        UpdateRope();
    }

    void UpdateMovementAngle()
    {
        Vector2 velocity = (bodyRb != null) ? bodyRb.linearVelocity : ((Vector2)body.position - lastBodyPos) / Time.deltaTime;

        if (velocity.magnitude > 0.1f)
        {
            currentMovementAngle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        }
        lastBodyPos = body.position;
    }

Vector2 FindBestPointInSector()
{
    Vector2 bestPoint = Vector2.zero;
    float bestScore = -1f;

    Vector2 velocity = (bodyRb != null) ? bodyRb.linearVelocity : ((Vector2)body.position - lastBodyPos) / Time.deltaTime;
    Vector2 predictedBodyPos = (Vector2)body.position + (velocity * predictionTime);

    float startAngle = currentMovementAngle - (angleArc / 2f);

    for (int i = 0; i < rayCount; i++)
    {
        float angle = startAngle + (i * (angleArc / (rayCount - 1)));
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        
        RaycastHit2D hit = Physics2D.Raycast(body.position, dir, maxReach, terrainLayer);
        
        if (hit.collider != null)
        {
            float dist = Vector2.Distance(predictedBodyPos, hit.point);
            
            // --- HYSTERESIS LOGIC ---
            // Calculate how different this angle is from our last successful step
            float angleDiff = Mathf.Abs(Mathf.DeltaAngle(angle, lastChosenAngle));
            
            // Give a "loyalty bonus" to points in the same direction 
            // This prevents flipping from floor to ceiling constantly
            float loyaltyBonus = Mathf.Lerp(1.5f, 1f, angleDiff / angleArc);
            float score = dist * loyaltyBonus;

            if (score > bestScore)
            {
                bestScore = score;
                bestPoint = hit.point;
                lastChosenAngle = angle; // Remember this direction
            }
        }
    }
    return bestPoint;
}

    void HandleStepAnimation()
    {
        if (stepProgress < 1f)
        {
            stepProgress += Time.deltaTime / stepDuration;
            float t = Mathf.Clamp01(stepProgress);
            
            // Strike logic: Retracts toward body then shoots to target
            Vector2 m1 = Vector2.Lerp(oldFootPosition, body.position, t);
            Vector2 m2 = Vector2.Lerp(body.position, lockedTarget, t);
            currentFootPosition = Vector2.Lerp(m1, m2, t);
        }
        else
        {
            currentFootPosition = lockedTarget;
        }
    }

    void StartStep(Vector2 newTarget)
    {
        stepProgress = 0f;
        oldFootPosition = currentFootPosition;
        lockedTarget = newTarget;
    }

    void UpdateRope()
    {
        line.SetPosition(0, body.position);
        for (int i = 1; i < line.positionCount; i++)
        {
            float t = i / (float)(line.positionCount - 1);
            Vector3 pos = Vector3.Lerp(body.position, currentFootPosition, t);
            
            // Sag physics - less sag when moving fast
            float speedFactor = (bodyRb != null) ? Mathf.Clamp01(bodyRb.linearVelocity.magnitude / 10f) : 0;
            float sagAmount = Mathf.Lerp(0.2f, 0.02f, speedFactor);
            float sag = Mathf.Sin(t * Mathf.PI) * sagAmount;
            
            pos.y -= sag;
            line.SetPosition(i, pos);
        }
    }
}