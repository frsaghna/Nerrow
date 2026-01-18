using UnityEngine;

public class Ledge : MonoBehaviour
{
    public Transform hangPoint;

    private void OnDrawGizmos()
    {
        if (hangPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(hangPoint.position, 0.07f);
        }
    }
}
