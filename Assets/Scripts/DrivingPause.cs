using UnityEngine;
using UnityEngine.SceneManagement;

public class DrivingPause : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private bool paused;
    private float previousTimeScale;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (paused)
        {
            Resume();
            return;
        }

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        paused = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!paused)
            return;

        Time.timeScale = previousTimeScale;
        paused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void Restart()
    {
        Resume();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Resume();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDisable()
    {
        Resume();
    }
}