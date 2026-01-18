using UnityEngine;
using System.Collections;

public class BreakBridgeJoint : MonoBehaviour
{
    private HingeJoint2D hinge;

    void Awake()
    {
        hinge = GetComponent<HingeJoint2D>();
    }

    void OnTriggerEnter2D(Collider2D other)
{
    if (!hinge) return;

    if (other.CompareTag("Player"))
    {
        StartCoroutine(DestroyJointNextFrame());
    }
}

IEnumerator DestroyJointNextFrame()
{
    yield return null;
    Destroy(hinge);
}

}
