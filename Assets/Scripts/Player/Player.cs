using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Base Health Settings")]
    [SerializeField] private float baseMaxHealth = 3f;
    [SerializeField] private int startScore = 0;

    [Header("Score Buffs")]
    [SerializeField] private int scorePerMaxHealthIncrease = 10;

    [Header("Level Timer Settings")]
    [SerializeField] private float levelOneTimeSeconds = 60f;
    [SerializeField] private float levelTwoTimeSeconds = 45f;

    public static float Health { get; private set; }
    public static float MaxHealth { get; private set; }
    public static int Score { get; private set; }

    private static float _baseMaxHealth;
    private static int _scorePerMaxHealthIncrease;

    public static event Action OnStatsChanged;

    private const string LevelOneSceneName = "level_1";
    private const string LevelTwoSceneName = "level_2";

    private void Awake()
    {
        _baseMaxHealth = baseMaxHealth;
        _scorePerMaxHealthIncrease = Mathf.Max(1, scorePerMaxHealthIncrease);

        Score = Mathf.Max(0, startScore);

        RecalculateMaxHealth();
        Health = MaxHealth;

        OnStatsChanged?.Invoke();

        ApplyTimerForScene(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyTimerForScene(scene.name);
    }

    private void ApplyTimerForScene(string sceneName)
    {
        float timeLimitSeconds = GetTimerLimitForScene(sceneName);
        bool enableTimer = timeLimitSeconds > 0f;
        LevelTimer.ConfigureTimer(timeLimitSeconds, enableTimer);
    }

    private float GetTimerLimitForScene(string sceneName)
    {
        if (sceneName == LevelOneSceneName)
        {
            return levelOneTimeSeconds;
        }

        if (sceneName == LevelTwoSceneName)
        {
            return levelTwoTimeSeconds;
        }

        return 0f;
    }

    public static void ApplyDamage(float damageAmount)
    {
        if (damageAmount <= 0f) return;

        if (Health - damageAmount <= 0f)
        {
            Health = 0f;
            OnStatsChanged?.Invoke();
            KillPlayer();
            return;
        }

        Health -= damageAmount;
        Debug.Log("Player took damage. Health: " + Health);

        OnStatsChanged?.Invoke();
    }

    public static void Heal(float healAmount)
    {
        if (healAmount <= 0f) return;

        Health = Mathf.Min(Health + healAmount, MaxHealth);
        Debug.Log("Player healed. Health: " + Health);

        OnStatsChanged?.Invoke();
    }

    public static void AddScore(int amount)
    {
        if (amount == 0) return;

        Score += amount;
        Debug.Log("Score changed. New score: " + Score);

        RecalculateMaxHealth();

        OnStatsChanged?.Invoke();
    }

    private static void RecalculateMaxHealth()
    {
        int bonusHpFromScore = Score / _scorePerMaxHealthIncrease;

        float newMaxHealth = _baseMaxHealth + bonusHpFromScore;

        if (Math.Abs(newMaxHealth - MaxHealth) > Mathf.Epsilon)
        {
            MaxHealth = newMaxHealth;

            Health = MaxHealth;
        }
    }

    private static void KillPlayer()
    {
        int deathSceneIndex = 3;
        Debug.Log("Player Has Died");
        SceneController.setScene(deathSceneIndex);
    }

    public static void KillPlayerByTimer()
    {
        Health = 0f;
        OnStatsChanged?.Invoke();
        KillPlayer();
    }
}
