using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] // Automatically adds Rigidbody if missing
public class MovingBlock : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(0, 5f, 0);
    public float moveSpeed = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool isMovingUp = false;
    private Rigidbody2D rb;

    private void Start()
    {
        startPos = transform.position;
        targetPos = startPos;
        
        rb = GetComponent<Rigidbody2D>();

        // IMPORTANT: Same settings as your FloatingObject
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true; 
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; // Makes movement silky smooth
    }

    public void Toggle(bool state)
    {
        isMovingUp = state;
        targetPos = startPos + (isMovingUp ? moveOffset : Vector3.zero);
    }

    // Use FixedUpdate for all physics-based movement
    private void FixedUpdate()
    {
        // Smoothly calculate the new position
        Vector3 newPos = Vector3.Lerp(rb.position, targetPos, Time.fixedDeltaTime * moveSpeed);
        
        // Use MovePosition so the player "sticks" to the platform
        rb.MovePosition(newPos);
    }

    public void ResetObject()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = startPos;
        targetPos = startPos;
        isMovingUp = false;
    }
}