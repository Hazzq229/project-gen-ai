using System.Collections;
using UnityEngine;
using TMPro;

public class StartCountdownUI : MonoBehaviour
{
    [Header("UI Setup")]
    [SerializeField] private GameObject countdownPanel;
    [SerializeField] private TextMeshProUGUI countdownText;

    [Header("Timings")]
    [SerializeField] private float stepDuration = 1.0f;
    [SerializeField] private float goDisplayDuration = 0.5f;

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
        if (newState == GameManager.GameState.Countdown)
        {
            StartCoroutine(CountdownRoutine());
        }
        else
        {
            if (countdownPanel != null) countdownPanel.SetActive(false);
        }
    }

    private IEnumerator CountdownRoutine()
    {
        if (countdownPanel != null) countdownPanel.SetActive(true);

        if (countdownText != null) countdownText.text = "3";
        yield return new WaitForSeconds(stepDuration);

        if (countdownText != null) countdownText.text = "2";
        yield return new WaitForSeconds(stepDuration);

        if (countdownText != null) countdownText.text = "1";
        yield return new WaitForSeconds(stepDuration);

        if (countdownText != null) countdownText.text = "GO!";
        yield return new WaitForSeconds(goDisplayDuration);

        if (countdownPanel != null) countdownPanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ChangeState(GameManager.GameState.Gameplay);
        }
    }
}