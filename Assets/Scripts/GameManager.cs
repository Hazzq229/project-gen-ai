using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        MainMenu,
        Countdown,
        Gameplay,
        GameOver
    }

    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    public event Action<GameState> OnStateChanged;

    [Header("Core References")]
    [SerializeField] private RaceManager raceManager;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private VehicleHealth playerHealth;
    [SerializeField] private BoostSystem boostSystem;
    [SerializeField] private OpponentSpawner opponentSpawner;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ChangeState(GameState.MainMenu);
    }

    public void ChangeState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"[GameManager] State berubah menjadi: {newState}");

        switch (newState)
        {
            case GameState.MainMenu:
                Time.timeScale = 0f;
                break;
            case GameState.Countdown:
                Time.timeScale = 1f;
                break;
            case GameState.Gameplay:
                Time.timeScale = 1f;
                if (raceManager != null)
                {
                    raceManager.StartRace();
                }
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }

        OnStateChanged?.Invoke(newState);
    }

    public void StartNewRace()
    {
        ResetAllGameplaySystems();
        ChangeState(GameState.Countdown);
    }

    public void ReturnToMainMenu()
    {
        ResetAllGameplaySystems();
        ChangeState(GameState.MainMenu);
    }

    public void TriggerGameOver(bool isWin)
    {
        if (CurrentState == GameState.GameOver) return;

        if (raceManager != null)
        {
            raceManager.EndRace(isWin ? RaceManager.RaceResult.Win : RaceManager.RaceResult.Lose);
        }

        ChangeState(GameState.GameOver);
    }

    private void ResetAllGameplaySystems()
    {
        Time.timeScale = 1f;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        if (boostSystem != null)
        {
            boostSystem.ResetBoost();
        }

        if (playerHealth != null)
        {
            playerHealth.ResetHealth();
        }

        if (playerController != null)
        {
            playerController.ResetPlayer();
        }

        if (opponentSpawner != null)
        {
            opponentSpawner.ResetSpawner();
        }

        if (raceManager != null)
        {
            raceManager.ResetRace();
        }
    }
}