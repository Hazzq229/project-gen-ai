using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Text Displays")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI positionText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("References")]
    [SerializeField] private RaceManager raceManager;

    private void Awake()
    {
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);
    }

    private void OnEnable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameManager.GameState newState)
    {
        bool isGameOver = (newState == GameManager.GameState.GameOver);
        if (gameOverPanel != null) gameOverPanel.SetActive(isGameOver);

        if (isGameOver)
        {
            DisplayResults();
        }
    }

    private void DisplayResults()
    {
        if (raceManager == null) return;

        bool isWin = (raceManager.FinalResult == RaceManager.RaceResult.Win);
        if (titleText != null)
        {
            titleText.text = isWin ? "YOU WIN!" : "YOU LOSE!";
            titleText.color = isWin ? Color.green : Color.red;
        }

        if (positionText != null)
        {
            positionText.text = $"POSITION: {raceManager.PlayerPosition}/{raceManager.TotalParticipants}";
        }

        if (scoreText != null && ScoreManager.Instance != null)
        {
            scoreText.text = $"FINAL SCORE: {ScoreManager.Instance.CurrentScore}";
        }
    }

    private void OnRestartClicked()
    {
        AudioManager.Instance.PlayButtonClick();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewRace();
        }
    }

    private void OnMainMenuClicked()
    {
        AudioManager.Instance.PlayButtonClick();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReturnToMainMenu();
        }
    }
}