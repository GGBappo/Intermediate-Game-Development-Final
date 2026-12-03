using UnityEngine;
using UnityEngine.SceneManagement;

public class DrivingPause : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private CargoManager cargoManager;

    private bool paused;
    private float previousTimeScale;

    private void Update()
    {
        // This scene also uses PlayerStats for pausing. A DrivingPause component
        // without a panel must not compete for the Escape key.
        if (pausePanel == null || (cargoManager != null && cargoManager.IsMissionFinished))
            return;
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
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!paused)
            return;

        paused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (cargoManager == null || !cargoManager.IsMissionFinished)
            Time.timeScale = previousTimeScale;
    }

    public void Restart()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDisable()
    {
        Resume();
    }
}
