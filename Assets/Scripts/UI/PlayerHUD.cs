using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Timer UI")]
    [SerializeField] private TMP_Text timerText;

    private void OnEnable()
    {
        Player.OnStatsChanged += UpdateHUD;
        LevelTimer.OnTimerChanged += UpdateTimer;
        UpdateHUD();
    }

    private void Start()
    {
        UpdateTimer();
    }

    private void OnDisable()
    {
        Player.OnStatsChanged -= UpdateHUD;
        LevelTimer.OnTimerChanged -= UpdateTimer;
    }

    private void UpdateHUD()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = Player.MaxHealth;
            healthSlider.value = Player.Health;
        }

        if (healthText != null)
        {
            healthText.text = $"{Player.Health}/{Player.MaxHealth}";
        }

        if (scoreText != null)
        {
            scoreText.text = Player.Score.ToString();
        }
    }

    private void UpdateTimer()
    {
        if (timerText != null)
        {
            if (LevelTimer.TimeLimit > 0f)
            {
                int minutes = Mathf.FloorToInt(LevelTimer.TimeRemaining / 60f);
                int seconds = Mathf.FloorToInt(LevelTimer.TimeRemaining % 60f);
                timerText.text = $"{minutes:00}:{seconds:00}";
                
                if (LevelTimer.TimeRemaining <= 10f)
                {
                    timerText.color = Color.red;
                }
                else if (LevelTimer.TimeRemaining <= 30f)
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
}
