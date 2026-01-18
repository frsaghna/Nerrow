using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FloatingObject : MonoBehaviour
{
    public Vector3 amplitude = new Vector3(0f, 1f, 0f);
    public float frequency = 2f;

    private Vector3 startPos;
    private Rigidbody2D rb;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        
        // Ensure the platform doesn't fall or get pushed
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.useFullKinematicContacts = true; 
    }

    void FixedUpdate() // Use FixedUpdate for physics movement
    {
        float sinValue = Mathf.Sin(Time.fixedTime * frequency);
        Vector3 targetPos = startPos + (amplitude * sinValue);
        
        // Use MovePosition so the physics engine tracks the movement
        rb.MovePosition(targetPos);
    }

public void ResetObject()
{
    rb.linearVelocity = Vector2.zero; // Clear any physics ghosting
    transform.position = startPos;
}
}