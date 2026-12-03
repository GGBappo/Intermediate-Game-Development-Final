using System.Collections.Generic;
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

    [Header("Destroyed Package Notification")]
    [Tooltip("Optional notification component. One is created on this GameObject automatically if missing.")]
    [SerializeField] private PackageDestroyedPopup destroyedPopup;
    [Tooltip("Font for both popup lines. Defaults to the game's Katales Broken SDF font.")]
    [SerializeField] private TMP_FontAsset popupFont;

    private readonly HashSet<Package> notifiedPackages = new HashSet<Package>();
    private bool isPaused;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (destroyedPopup == null)
            destroyedPopup = GetComponent<PackageDestroyedPopup>();
        if (destroyedPopup == null)
            destroyedPopup = gameObject.AddComponent<PackageDestroyedPopup>();

        if (destroyedPopup != null && popupFont != null)
            destroyedPopup.SetFont(popupFont);
    }

    private void OnEnable()
    {
        if (cargoManager != null)
            cargoManager.OnPackageDestroyed += OnPackageDestroyed;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        // CargoManager.Awake may run before this object's event subscription.
        // Recover notifications for packages that began the scene at zero HP.
        if (cargoManager != null)
            foreach (Package package in cargoManager.ActivePackages)
                if (package != null && package.IsDestroyed)
                    OnPackageDestroyed(package);
    }

    private void OnPackageDestroyed(Package package)
    {
        if (package == null || !notifiedPackages.Add(package))
            return;

        if (destroyedPopup != null)
            destroyedPopup.Show(package.PackageName);
    }

    private void Update()
    {
        if (cargoManager != null)
        {
            if (totalPackagesDestroyedText != null)
                totalPackagesDestroyedText.text = $"Packages Destroyed: {cargoManager.TotalPackagesDestroyed}";
            if (totalPackagesDeliveredText != null)
                totalPackagesDeliveredText.text = $"Packages Delivered: {cargoManager.DeliveriesCompleted}";
            if (totalDamageTakenText != null)
                totalDamageTakenText.text = $"Damage Taken: {Mathf.RoundToInt(cargoManager.TotalDamageTaken)}";

            if (winOrLoseText != null && cargoManager.IsMissionFinished)
                winOrLoseText.text = cargoManager.MissionTimedOut ||
                    cargoManager.TotalPackagesDestroyed > 0 ? "You Lose!" : "You Win!";
        }

        if (Input.GetKeyDown(KeyCode.Escape) &&
            (cargoManager == null || !cargoManager.IsMissionFinished))
        {
            if (isPaused)
                OnResumeClicked();
            else
                PauseGame();
        }
    }

    private void PauseGame()
    {
        if (pauseScreen == null)
            return;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        isPaused = true;
        pauseScreen.SetActive(true);
    }

    public void OnResumeClicked()
    {
        if (!isPaused)
            return;

        isPaused = false;
        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        if (cargoManager == null || !cargoManager.IsMissionFinished)
            Time.timeScale = previousTimeScale;
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnQuitClicked()
    {
        Time.timeScale = 1f;
#if UNITY_WEBGL && !UNITY_EDITOR
        // Browsers cannot quit a tab through Application.Quit().
        SceneManager.LoadScene("MainMenu");
#else
        Application.Quit();
#endif
    }

    private void OnDisable()
    {
        if (cargoManager != null)
            cargoManager.OnPackageDestroyed -= OnPackageDestroyed;
    }
}
