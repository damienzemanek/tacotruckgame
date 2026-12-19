using System;
using DesignPatterns.CreationalPatterns;
using TMPro;
using UnityEngine;

public class TimeTracker : Singleton<TimeTracker>
{
    public TextMeshProUGUI txt_timer;
    public float currentTime;
    private bool won;
    public bool startedShift;
    public void StartShift() => startedShift = true;
    
    private void Update()
    {
        if(won) return;
        if (!startedShift) return;
        currentTime += Time.deltaTime;
        TimeSpan t = TimeSpan.FromSeconds(currentTime);
        txt_timer.text = $"Current Time: {t:mm\\:ss\\:ff}";
    }

    public void Won()
    {
        won = true;
        var hs = PersistentConfigurationDataHolder.Instance.highestScore;
        if (currentTime < hs || hs <= 1f)
        {
            PersistentConfigurationDataHolder.Instance.highestScore = currentTime;
            Debug.Log("New High Score!");
        }
    }
    
}
