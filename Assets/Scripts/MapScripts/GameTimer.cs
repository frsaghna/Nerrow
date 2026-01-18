using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;
    public float time;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (Time.timeScale > 0f)
            time += Time.deltaTime;
    }

    public void ResetTimer()
    {
        time = 0f;
    }
}
