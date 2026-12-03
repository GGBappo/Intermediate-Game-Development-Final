using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private CargoManager cargoManager;
    [SerializeField, Min(0f)] private float timeLimit = 300f;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject timer;

    private Coroutine timerRoutine;

    private void Start()
    {
        StartTimer();
    }

    public void StartTimer()
    {
        if (timerRoutine != null)
            StopCoroutine(timerRoutine);
        if (timer != null)
            timer.SetActive(true);
        timerRoutine = StartCoroutine(UpdateTimer());
    }

    public IEnumerator UpdateTimer()
    {
        float remainingTime = Mathf.Max(0f, timeLimit);
        while (remainingTime > 0f)
        {
            if (cargoManager != null && cargoManager.IsMissionFinished)
            {
                timerRoutine = null;
                yield break;
            }

            if (timerText != null)
                timerText.text = $"Time Remaining: {Mathf.CeilToInt(remainingTime)}s";

            // deltaTime respects pause; unlike subtracting one second per yield,
            // this remains accurate even when frame scheduling is irregular.
            remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
            yield return null;
        }

        if (cargoManager != null && !cargoManager.IsMissionFinished)
        {
            if (timerText != null)
                timerText.text = "Time's Up!";
            cargoManager.ShowEndingScreen();
        }

        timerRoutine = null;
    }

    private void OnDisable()
    {
        if (timerRoutine != null)
        {
            StopCoroutine(timerRoutine);
            timerRoutine = null;
        }
    }
}
