using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] CargoManager cargoManager;

    [SerializeField] private float timeLimit = 300f; // 5 minutes
    

    [SerializeField] TMPro.TMP_Text timerText;
    [SerializeField] private GameObject timer;

    private void Start()
    {
        StartTimer();
    }

    public void StartTimer()
    {
        timer.SetActive(true);
        StartCoroutine(UpdateTimer());
    }

     public IEnumerator UpdateTimer()
    {
        float remainingTime = timeLimit;
        while (remainingTime > 0)
        {
            timerText.text = $"Time Remaining: {Mathf.CeilToInt(remainingTime)}s";
            yield return new WaitForSeconds(1f);
            remainingTime -= 1f;
        }
        timerText.text = "Time's Up!";
        //Freeze game
        Time.timeScale = 0f;
        cargoManager.ShowEndingScreen();
    }
}
