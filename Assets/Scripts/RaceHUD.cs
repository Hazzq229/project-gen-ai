using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RaceHUD : MonoBehaviour
{
    [Header("HUD Panels")]
    [SerializeField] private GameObject hudContainer;

    [Header("Top HUD Elements")]
    [SerializeField] private TextMeshProUGUI positionText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Slider progressBar;

    [Header("Bottom HUD Elements")]
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI boostUnitsText;
    [SerializeField] private GameObject[] hpIcons;
    [SerializeField] private GameObject boostActiveGlow;

    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private RaceManager raceManager;
    [SerializeField] private VehicleHealth playerHealth;
    [SerializeField] private BoostSystem boostSystem;

    private void OnEnable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged += HandleStateChanged;
        if (ScoreManager.Instance != null) ScoreManager.Instance.OnScoreChanged += UpdateScoreUI;
        if (boostSystem != null)
        {
            boostSystem.OnBoostChanged += UpdateBoostUnitsUI;
            boostSystem.OnBoostActivated += () => SetBoostGlow(true);
            boostSystem.OnBoostDeactivated += () => SetBoostGlow(false);
        }
        if (playerHealth != null) playerHealth.OnHealthChanged += UpdateHPUI;
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleStateChanged;
        if (ScoreManager.Instance != null) ScoreManager.Instance.OnScoreChanged -= UpdateScoreUI;
    }

    private void Update()
    {
        if (hudContainer == null || !hudContainer.activeSelf) return;

        UpdateSpeedometerUI();
        UpdateTimerUI();
        UpdatePositionUI();
        UpdateProgressBarUI();
    }

    private void HandleStateChanged(GameManager.GameState newState)
    {
        bool isGameplayActive = (newState == GameManager.GameState.Gameplay || newState == GameManager.GameState.Countdown);
        if (hudContainer != null) hudContainer.SetActive(isGameplayActive);

        if (newState == GameManager.GameState.Countdown)
        {
            RefreshAllUI();
        }
    }

    private void RefreshAllUI()
    {
        if (ScoreManager.Instance != null) UpdateScoreUI(ScoreManager.Instance.CurrentScore);
        if (boostSystem != null) UpdateBoostUnitsUI(boostSystem.CurrentBoostUnits);
        if (playerHealth != null) UpdateHPUI(3);
        SetBoostGlow(false);
    }

    private void UpdateSpeedometerUI()
    {
        if (playerController != null && speedText != null)
        {
            speedText.text = $"{Mathf.RoundToInt(playerController.CurrentSpeed)}";
        }
    }

    private void UpdateTimerUI()
    {
        if (raceManager != null && timerText != null)
        {
            float time = raceManager.RemainingTime;
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private void UpdatePositionUI()
    {
        if (raceManager != null && positionText != null)
        {
            positionText.text = $"{raceManager.PlayerPosition}/{raceManager.TotalParticipants}";
        }
    }

    private void UpdateProgressBarUI()
    {
        if (raceManager != null && progressBar != null)
        {
            float progressRatio = raceManager.PlayerProgress / raceManager.FinishDistance;
            progressBar.value = Mathf.Clamp01(progressRatio);
        }
    }

    private void UpdateScoreUI(int newScore)
    {
        if (scoreText != null) scoreText.text = $"SCORE: {newScore}";
    }

    private void UpdateBoostUnitsUI(int units)
    {
        if (boostUnitsText != null) boostUnitsText.text = $"{units}/3";
    }

    private void UpdateHPUI(int currentHP)
    {
        if (hpIcons == null) return;
        for (int i = 0; i < hpIcons.Length; i++)
        {
            if (hpIcons[i] != null)
            {
                hpIcons[i].SetActive(i < currentHP);
            }
        }
    }

    private void SetBoostGlow(bool active)
    {
        if (boostActiveGlow != null) boostActiveGlow.SetActive(active);
    }
}