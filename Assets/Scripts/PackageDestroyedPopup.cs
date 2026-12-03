using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple text-only destroyed-package notification, independent of the results UI.
/// Multiple events are queued so no package's notification is lost.
/// </summary>
public class PackageDestroyedPopup : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float displaySeconds = 2.5f;
    [SerializeField, Min(0f)] private float fadeSeconds = 0.2f;

    private readonly Queue<string> pending = new Queue<string>();
    private GameObject canvasObject;
    private CanvasGroup notificationGroup;
    private TMP_Text headline;
    private Coroutine displayRoutine;

    public string CurrentMessage => headline != null ? headline.text : string.Empty;
    public bool IsShowing => notificationGroup != null && notificationGroup.gameObject.activeSelf;

    private void Awake()
    {
        EnsureCanvas();
    }

    public void Show(string packageName)
    {
        EnsureCanvas();
        if (headline == null)
            return;

        string label = string.IsNullOrWhiteSpace(packageName)
            ? "Package" : packageName.Trim();

        pending.Enqueue(label + " destroyed");

        if (displayRoutine == null && isActiveAndEnabled)
            displayRoutine = StartCoroutine(DisplayNotifications());
    }

    private void EnsureCanvas()
    {
        if (canvasObject != null)
            return;

        // A standalone screen-space overlay remains visible while other
        // HUD panels and the end-of-mission results screen are hidden.
        canvasObject = new GameObject("Destroyed Cargo HUD Canvas",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // No border, panel, accent stripe, or movement: just readable text.
        GameObject notification = new GameObject("Package Destroyed Notification",
            typeof(RectTransform), typeof(CanvasGroup));
        notification.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = notification.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.82f);
        rect.anchorMax = new Vector2(0.5f, 0.82f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1050f, 115f);
        rect.anchoredPosition = Vector2.zero;

        notificationGroup = notification.GetComponent<CanvasGroup>();
        notificationGroup.alpha = 0f;
        notificationGroup.interactable = false;
        notificationGroup.blocksRaycasts = false;

        headline = CreateLine(notification.transform, "Headline", 0f, 51f,
            43f, FontStyles.Bold, new Color(1f, 0.52f, 0.3f));
        TMP_Text subtitle = CreateLine(notification.transform, "Subtitle", -44f, 43f,
            23f, FontStyles.Normal, Color.white);
        subtitle.text = "Cargo ruined — still deliverable at its checkpoint";

        notification.SetActive(false);
    }

    private static TMP_Text CreateLine(Transform parent, string name,
        float offsetY, float height, float fontSize, FontStyles style, Color color)
    {
        GameObject textObject = new GameObject(name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.enableAutoSizing = true;
        text.fontSizeMin = 16f;
        text.fontSizeMax = fontSize;
        text.raycastTarget = false;
        text.richText = false;

        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = new Vector2(1000f, height);
        textRect.anchoredPosition = new Vector2(0f, offsetY);
        return text;
    }

    private IEnumerator DisplayNotifications()
    {
        while (pending.Count > 0)
        {
            headline.text = pending.Dequeue();
            notificationGroup.gameObject.SetActive(true);

            yield return Fade(0f, 1f);

            // Unscaled time lets the message finish even while paused.
            float elapsed = 0f;
            while (elapsed < displaySeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return Fade(1f, 0f);
            notificationGroup.gameObject.SetActive(false);
        }

        displayRoutine = null;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float duration = Mathf.Max(0.01f, fadeSeconds);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            notificationGroup.alpha = Mathf.Lerp(startAlpha, endAlpha,
                Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        notificationGroup.alpha = endAlpha;
    }

    private void OnDisable()
    {
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
            displayRoutine = null;
        }

        pending.Clear();
        if (notificationGroup != null)
            notificationGroup.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (canvasObject != null)
            Destroy(canvasObject);
    }
}
