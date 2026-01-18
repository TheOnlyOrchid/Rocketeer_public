using System;
using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float timeLimitSeconds = 60f;
    [SerializeField] private bool timerEnabled = true;

    [Header("Timer UI")]
    [SerializeField] private TMP_Text timerText;

    private const float MinimumTimerSeconds = 0.1f;

    public static float TimeRemaining { get; private set; }
    public static float TimeLimit { get; private set; }
    public static bool IsTimerActive { get; private set; }
    
    public static event Action OnTimerChanged;
    public static event Action OnTimerExpired;

    private bool hasExpired = false;
    private bool instanceTimerEnabled = false;
    private static LevelTimer currentInstance;
    private static bool hasPendingSettings = false;
    private static float pendingTimeLimitSeconds = 0f;
    private static bool pendingTimerEnabled = false;

    private void Awake()
    {
        currentInstance = this;
        if (hasPendingSettings)
        {
            ApplySettings(pendingTimeLimitSeconds, pendingTimerEnabled);
            hasPendingSettings = false;
        }
        else
        {
            ApplySettings(timeLimitSeconds, timerEnabled);
        }
    }

    private void Update()
    {
        if (!IsTimerActive || hasExpired)
            return;

        TimeRemaining -= Time.deltaTime;

        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            hasExpired = true;
            OnTimerExpired?.Invoke();
            KillPlayerDueToTimeout();
        }
        
        UpdateTimerText();
        OnTimerChanged?.Invoke();
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
        {
            if (TimeLimit > 0f)
            {
                int minutes = Mathf.FloorToInt(TimeRemaining / 60f);
                int seconds = Mathf.FloorToInt(TimeRemaining % 60f);
                timerText.text = $"{minutes:00}:{seconds:00}";
                
                if (TimeRemaining <= 10f)
                {
                    timerText.color = Color.red;
                }
                else if (TimeRemaining <= 30f)
                {
                    timerText.color = Color.yellow;
                }
                else
                {
                    timerText.color = Color.white;
                }
            }
            else
            {
                timerText.text = "";
            }
        }
    }

    private void KillPlayerDueToTimeout()
    {
        Debug.Log("Level timer expired! Player dies.");
        Player.KillPlayerByTimer();
    }

    public static void ConfigureTimer(float timeLimitSeconds, bool enabled)
    {
        if (currentInstance == null)
        {
            hasPendingSettings = true;
            pendingTimeLimitSeconds = timeLimitSeconds;
            pendingTimerEnabled = enabled;
            return;
        }

        currentInstance.ApplySettings(timeLimitSeconds, enabled);
    }

    private void ApplySettings(float timeLimitSeconds, bool enabled)
    {
        bool shouldEnable = enabled && timeLimitSeconds > 0f;

        instanceTimerEnabled = enabled;
        hasExpired = false;

        if (!shouldEnable)
        {
            TimeLimit = 0f;
            TimeRemaining = 0f;
            IsTimerActive = false;
        }
        else
        {
            TimeLimit = Mathf.Max(MinimumTimerSeconds, timeLimitSeconds);
            TimeRemaining = TimeLimit;
            IsTimerActive = true;
        }

        UpdateTimerText();
        OnTimerChanged?.Invoke();
    }

    public static void PauseTimer()
    {
        IsTimerActive = false;
    }

    public static void ResumeTimer()
    {
        if (currentInstance != null && currentInstance.instanceTimerEnabled)
        {
            IsTimerActive = true;
        }
    }

    public static void AddTime(float seconds)
    {
        if (seconds <= 0f) return;
        if (currentInstance == null) return;
        if (!currentInstance.instanceTimerEnabled || currentInstance.hasExpired) return;
        if (TimeLimit <= 0f) return;
        
        TimeRemaining = Mathf.Min(TimeRemaining + seconds, TimeLimit);
        OnTimerChanged?.Invoke();
    }

    public static float GetTimerProgress()
    {
        if (TimeLimit <= 0f) return 1.0f;
        return TimeRemaining / TimeLimit;
    }
}
