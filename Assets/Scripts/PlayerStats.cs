using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private CargoManager cargoManager;

    [SerializeField] private TextMeshProUGUI totalPackagesDestroyedText;
    [SerializeField] private TextMeshProUGUI totalPackagesDeliveredText;
    [SerializeField] private TextMeshProUGUI totalDamageTakenText;
    [SerializeField] private TextMeshProUGUI winOrLoseText;

    [SerializeField] private GameObject pauseScreen;

    private bool isPaused;
    private float previousTimeScale = 1f;

    private void Start()
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    private void Update()
    {
        UpdateDamageTakenText();
        UpdatePackagesDeliveredText();
        UpdatePackagesDestroyedText();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                OnResumeClicked();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void PauseGame()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        isPaused = true;
        pauseScreen.SetActive(true);
    }

    private void UpdatePackagesDestroyedText()
    {
        totalPackagesDestroyedText.text =
            $"Packages Destroyed: {cargoManager.TotalPackagesDestroyed}";
    }

    private void UpdatePackagesDeliveredText()
    {
        if (cargoManager.DeliveriesCompleted != cargoManager.Deliveries.Count)
        {
            winOrLoseText.text = "You Lose!";
        }
        else
        {
            winOrLoseText.text = "You Win!";
        }

        totalPackagesDeliveredText.text =
            $"Packages Delivered: {cargoManager.DeliveriesCompleted}";
    }

    private void UpdateDamageTakenText()
    {
        totalDamageTakenText.text =
            $"Damage Taken: {Mathf.RoundToInt(cargoManager.TotalDamageTaken)}";
    }

    public void OnResumeClicked()
    {
        Time.timeScale = previousTimeScale;
        isPaused = false;
        pauseScreen.SetActive(false);
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnQuitClicked()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}

