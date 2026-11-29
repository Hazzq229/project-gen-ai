using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button backFromCreditsButton;

    private void Awake()
    {
        if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
        if (creditsButton != null) creditsButton.onClick.AddListener(OnCreditsClicked);
        if (backFromCreditsButton != null) backFromCreditsButton.onClick.AddListener(OnBackFromCreditsClicked);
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
        bool isMenu = (newState == GameManager.GameState.MainMenu);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(isMenu);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    private void OnPlayClicked()
    {
        AudioManager.Instance.PlayPlayButtonSFX();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewRace();
        }
    }

    private void OnCreditsClicked()
    {
        AudioManager.Instance.PlayButtonClick();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    private void OnBackFromCreditsClicked()
    {
        AudioManager.Instance.PlayButtonClick();
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }
}