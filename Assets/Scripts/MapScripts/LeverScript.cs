using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    public bool isOn = false;
    public Transform handle;
    public float rotationAngle = 80f;
    public float rotationSpeed = 5f;

    public MovingBlock connectedBlock;

    private Quaternion onRotation;
    private Quaternion offRotation;

    private void Start()
    {
        offRotation = handle.localRotation;
        onRotation = offRotation * Quaternion.Euler(0, 0, -rotationAngle);
    }

    public void Interact()
    {
        isOn = !isOn;
        if (connectedBlock != null)
            connectedBlock.Toggle(isOn);
    }


    // --- Reset
    public void ResetObject()
    {
        isOn = false;
        
        // Snap the handle back to starting rotation immediately
        if (handle != null)
            handle.localRotation = offRotation;

        // Ensure the connected block also turns off
        if (connectedBlock != null)
            connectedBlock.Toggle(false);
    }


    private void Update()
    {
        if (handle != null)
        {
            Quaternion target = isOn ? onRotation : offRotation;
            handle.localRotation = Quaternion.Lerp(handle.localRotation, target, Time.deltaTime * rotationSpeed);
        }
    }
}
