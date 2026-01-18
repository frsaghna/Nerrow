using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndSceneUI : MonoBehaviour
{
    public TMP_Text timeText;

    void Start()
    {
        float t = GameTimer.Instance.time;
        timeText.text = $"Time: {FormatTime(t)}";
    }

    string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60f);
        int seconds = Mathf.FloorToInt(t % 60f);
        int ms = Mathf.FloorToInt((t * 1000f) % 1000f);
        return $"{minutes:00}:{seconds:00}.{ms:000}";
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
