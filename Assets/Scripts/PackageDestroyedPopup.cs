using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A self-contained HUD notification. Its canvas is independent of the results
/// screen so it remains visible while the player is driving.
/// </summary>
public class PackageDestroyedPopup : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float displaySeconds = 2.5f;
    [SerializeField, Min(0f)] private float fadeSeconds = 0.25f;

    private readonly Queue<string> pending = new Queue<string>();
    private GameObject canvasObject;
    private RectTransform panelRect;
    private CanvasGroup panelGroup;
    private TMP_Text headline;
    private TMP_Text subtitle;
    [SerializeField] private TMP_FontAsset popupFont;

    public void SetFont(TMP_FontAsset font)
    {
        if (font == null) return;
        popupFont = font;
        if (headline != null) headline.font = font;
        if (subtitle != null) subtitle.font = font;
    }
    private Coroutine displayRoutine;

    public string CurrentMessage => headline != null ? headline.text : string.Empty;
    public bool IsShowing => panelGroup != null && panelGroup.gameObject.activeSelf;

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
            ? "Package"
            : packageName.Trim();

        pending.Enqueue(label + " destroyed");

        if (displayRoutine == null && isActiveAndEnabled)
            displayRoutine = StartCoroutine(DisplayNotifications());
    }

    private void EnsureCanvas()
    {
        if (canvasObject != null)
            return;

        if (popupFont == null)
            popupFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/Katales Broken copy SDF");

        // Separate overlay guarantees visibility even if the results-screen
        // UI containing the stats text is currently inactive.
        canvasObject = new GameObject("Destroyed Cargo HUD Canvas",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        // Keep this as a root screen-space canvas, independent of UI parents.
        canvasObject.transform.SetParent(null, false);
        canvasObject.transform.localScale = Vector3.one;

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GameObject panel = new GameObject("Destroyed Package Notification",
            typeof(RectTransform), typeof(CanvasRenderer),
            typeof(Image), typeof(CanvasGroup));
        panel.transform.SetParent(canvasObject.transform, false);

        panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.85f);
        panelRect.anchorMax = new Vector2(0.5f, 0.85f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(790f, 118f);
        panelRect.anchoredPosition = Vector2.zero;

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.09f, 0.12f, 0.14f, 0.88f);
        background.raycastTarget = false;

        panelGroup = panel.GetComponent<CanvasGroup>();
        panelGroup.alpha = 0f;
        panelGroup.interactable = false;
        panelGroup.blocksRaycasts = false;

        headline = MakeText(panel.transform, "Headline",
            new Vector2(22f, 44f), new Vector2(-22f, -8f),
            40f, FontStyles.Bold, new Color(1f, 0.78f, 0.56f, 1f));

        subtitle = MakeText(panel.transform, "Subtitle",
            new Vector2(22f, 8f), new Vector2(-22f, -58f),
            23f, FontStyles.Normal, new Color(0.86f, 0.93f, 0.95f, 1f));
        subtitle.text = "Cargo ruined — still deliverable at its checkpoint";
        SetFont(popupFont);

        panel.SetActive(false);
    }

    private static TMP_Text MakeText(Transform parent, string title,
        Vector2 offsetMin, Vector2 offsetMax, float size,
        FontStyles style, Color color)
    {
        GameObject obj = new GameObject(title,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);

        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 17f;
        text.fontSizeMax = size;
        text.richText = false;
        text.raycastTarget = false;
        text.text = "";

        RectTransform rect = text.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return text;
    }

    private IEnumerator DisplayNotifications()
    {
        while (pending.Count > 0)
        {
            headline.text = pending.Dequeue();
            panelGroup.gameObject.SetActive(true);

            yield return Fade(0f, 1f, true);

            float elapsed = 0f;
            while (elapsed < displaySeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return Fade(1f, 0f, false);
            panelGroup.gameObject.SetActive(false);
        }

        displayRoutine = null;
    }

    private IEnumerator Fade(float from, float to, bool entering)
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, fadeSeconds);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            panelGroup.alpha = Mathf.Lerp(from, to, t);
            panelRect.anchoredPosition = new Vector2(
                0f, entering ? Mathf.Lerp(-10f, 0f, t) : Mathf.Lerp(0f, -10f, t));
            yield return null;
        }
        panelGroup.alpha = to;
    }

    private void OnDisable()
    {
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
            displayRoutine = null;
        }

        pending.Clear();
        if (panelGroup != null)
            panelGroup.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (canvasObject != null)
            Destroy(canvasObject);
    }
}
