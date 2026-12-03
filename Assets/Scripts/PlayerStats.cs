using System.Collections;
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

    [Header("Destroyed Package Popup")]
    [Tooltip("Optional. If unset, a temporary TMP message is created on the existing HUD Canvas.")]
    [SerializeField] private TMP_Text destroyedPopupText;
    [SerializeField, Min(0.1f)] private float popupDuration = 2.5f;

    private bool isPaused;
    private float previousTimeScale = 1f;
    private Coroutine popupRoutine;
    private bool ownsPopup;

    private void OnEnable()
    {
        if (cargoManager != null)
            cargoManager.OnPackageDestroyed += OnPackageDestroyed;
    }

    private void Start()
    {
        // Ensure a new level is never loaded still frozen from the previous one.
        Time.timeScale = 1f;
        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        CreatePopupIfNeeded();
        if (destroyedPopupText != null)
            destroyedPopupText.gameObject.SetActive(false);
    }

    private void CreatePopupIfNeeded()
    {
        if (destroyedPopupText != null || totalPackagesDestroyedText == null)
            return;

        Canvas canvas = totalPackagesDestroyedText.GetComponentInParent<Canvas>(true);
        if (canvas == null)
        {
            Debug.LogWarning("No HUD Canvas found for the destroyed-package popup.", this);
            return;
        }

        GameObject popupObject = new GameObject(
            "Package Destroyed Popup",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));

        popupObject.transform.SetParent(canvas.transform, false);
        popupObject.transform.SetAsLastSibling();

        TextMeshProUGUI popup = popupObject.GetComponent<TextMeshProUGUI>();
        popup.font = totalPackagesDestroyedText.font;
        popup.fontSize = 40f;
        popup.color = new Color(1f, 0.45f, 0.3f, 1f);
        popup.alignment = TextAlignmentOptions.Center;
        popup.raycastTarget = false;
        popup.text = "";

        RectTransform rect = popup.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.78f);
        rect.anchorMax = new Vector2(0.5f, 0.78f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(900f, 110f);

        destroyedPopupText = popup;
        ownsPopup = true;
    }

    private void OnPackageDestroyed(Package package)
    {
        if (package == null)
            return;

        CreatePopupIfNeeded();
        if (destroyedPopupText == null)
            return;

        if (popupRoutine != null)
            StopCoroutine(popupRoutine);

        destroyedPopupText.text = $"{package.PackageName} destroyed";
        destroyedPopupText.gameObject.SetActive(true);
        popupRoutine = StartCoroutine(HidePopupAfterDelay());
    }

    private IEnumerator HidePopupAfterDelay()
    {
        // Still disappears if the player pauses while the popup is visible.
        yield return new WaitForSecondsRealtime(popupDuration);
        if (destroyedPopupText != null)
            destroyedPopupText.gameObject.SetActive(false);
        popupRoutine = null;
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
                winOrLoseText.text = cargoManager.MissionTimedOut || cargoManager.TotalPackagesDestroyed > 0
                    ? "You Lose!" : "You Win!";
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
        Application.Quit();
    }

    private void OnDisable()
    {
        if (cargoManager != null)
            cargoManager.OnPackageDestroyed -= OnPackageDestroyed;

        if (popupRoutine != null)
        {
            StopCoroutine(popupRoutine);
            popupRoutine = null;
        }
    }

    private void OnDestroy()
    {
        if (ownsPopup && destroyedPopupText != null)
            Destroy(destroyedPopupText.gameObject);
    }
}
