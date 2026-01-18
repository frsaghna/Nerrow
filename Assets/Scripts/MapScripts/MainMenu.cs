using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
public void NewGame()
{
    Time.timeScale = 1f;
    SaveManager.Clear();

    if (GameTimer.Instance != null)
        GameTimer.Instance.ResetTimer();

    SceneManager.LoadScene(1);
}

    public void ContinueGame()
    {
        if (SaveManager.HasSave())
        {
            Time.timeScale = 1f;   // RESET TIME
            SceneManager.LoadScene(1);
        }
    }


    public void Quit()
    {
        Application.Quit();
    }
}
