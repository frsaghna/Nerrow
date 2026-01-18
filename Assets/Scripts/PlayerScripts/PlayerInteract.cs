// PlayerInteract.cs
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    private IInteractable current;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable))
            current = interactable;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable) && interactable == current)
            current = null;
    }

    void Update()
    {
        if (current != null && Input.GetKeyDown(KeyCode.E))
            current.Interact();
      
    }
}
