using UnityEngine;

public class ResettableObject : MonoBehaviour
{
    Vector3 startPos;
    Quaternion startRot;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
        startRot = transform.rotation;
    }

    public void ResetObject()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.SetPositionAndRotation(startPos, startRot);
    }
}
