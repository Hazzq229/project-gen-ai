using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Start, Playing, GameOver }
    public GameState currentState = GameState.Start;

    public float distanceTraveled = 0f;
    public PlayerController player;

    void Awake()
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

    void Start()
    {
        currentState = GameState.Playing;
        distanceTraveled = 0f;
    }

    void Update()
    {
        if (currentState == GameState.Playing && player != null)
        {
            distanceTraveled += player.currentSpeed * Time.deltaTime;
        }
    }

    public void TriggerGameOver()
    {
        currentState = GameState.GameOver;
    }
}