using UnityEngine;

public class SkyboxController : MonoBehaviour
{
    public Material skyboxMat;

    [Header("Brightness Tuning")]
    public float minY = -10f; // Height where it's darkest
    public float maxY = 20f;  // Height where it's brightest
    public float minExposure = 0.05f;
    public float maxExposure = 1.2f;

    void Update()
    {
        if (skyboxMat != null)
        {
            // 1. Calculate where the player is between Min and Max Y
            // InverseLerp gives us a 0 to 1 value
            float t = Mathf.InverseLerp(minY, maxY, transform.position.y);

            // 2. Map that 0-1 value to our Exposure range
            float currentExposure = Mathf.Lerp(minExposure, maxExposure, t);

            // 3. Set the built-in property "_Exposure"
            skyboxMat.SetFloat("_Exposure", currentExposure);
        }
    }
}