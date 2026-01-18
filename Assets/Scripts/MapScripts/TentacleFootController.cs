using UnityEngine;

public class TentacleFootController : MonoBehaviour
{
    [Header("Bones")]
    public Transform footBone;

    [Header("Stepping")]
    public LayerMask groundLayer;
    public float stepDistance = 0.5f;
    public float stepHeight = 0.2f;
    public float stepSpeed = 6f;

    Vector3 currentPos;
    Vector3 targetPos;
    float stepT;
    bool stepping;

    void Start()
    {
        currentPos = footBone.position;
        targetPos = currentPos;
    }

    void Update()
    {
        Vector3 desired = FindGround();

        if (!stepping && Vector3.Distance(currentPos, desired) > stepDistance)
        {
            stepping = true;
            stepT = 0f;
            targetPos = desired;
        }

        if (stepping)
        {
            stepT += Time.deltaTime * stepSpeed;

            Vector3 mid =
                (currentPos + targetPos) * 0.5f +
                Vector3.up * stepHeight;

            footBone.position =
                Vector3.Lerp(
                    Vector3.Lerp(currentPos, mid, stepT),
                    Vector3.Lerp(mid, targetPos, stepT),
                    stepT
                );

            if (stepT >= 1f)
            {
                stepping = false;
                currentPos = targetPos;
            }
        }
        else
        {
            footBone.position = currentPos;
        }
    }

    Vector3 FindGround()
    {
        RaycastHit2D hit =
            Physics2D.Raycast(
                footBone.position + Vector3.up,
                Vector2.down,
                2f,
                groundLayer
            );

        return hit ? hit.point : footBone.position;
    }
}
