using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource engineSource;

    [Header("BGM Clips")]
    [SerializeField] private AudioClip bgmMainMenu;
    [SerializeField] private AudioClip bgmInGame;
    [SerializeField] private AudioClip bgmVictory;
    [SerializeField] private AudioClip bgmLoss;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip sfxButtonClick;
    [SerializeField] private AudioClip sfxPlay;
    [SerializeField] private AudioClip sfxEngineIdle;
    [SerializeField] private AudioClip sfxEngineAccel;
    [SerializeField] private AudioClip sfxBrake;
    [SerializeField] private AudioClip sfxCountdown;
    [SerializeField] private AudioClip sfxBoost;
    [SerializeField] private AudioClip sfxDamage;
    [SerializeField] private AudioClip sfxExplosion;
    [SerializeField] private AudioClip sfxWarning;

    [Header("System References")]
    [SerializeField] private RaceManager raceManager;

    private AudioClip currentEngineClip;
    private bool isSubscribedToGM = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (bgmSource != null)
        {
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.ignoreListenerPause = true;
        }

        if (engineSource != null)
        {
            engineSource.loop = true;
            engineSource.playOnAwake = false;
        }

        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }
    }

    private void OnEnable()
    {
        TrySubscribeToGameManager();
    }

    private void Start()
    {
        TrySubscribeToGameManager();
        if (GameManager.Instance != null)
        {
            HandleGameStateChanged(GameManager.Instance.CurrentState);
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null && isSubscribedToGM)
        {
            GameManager.Instance.OnStateChanged -= HandleGameStateChanged;
            isSubscribedToGM = false;
        }
    }

    private void TrySubscribeToGameManager()
    {
        if (!isSubscribedToGM && GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += HandleGameStateChanged;
            isSubscribedToGM = true;
        }
    }

    public void HandleGameStateChanged(GameManager.GameState newState)
    {
        switch (newState)
        {
            case GameManager.GameState.MainMenu:
                PlayBGM(bgmMainMenu);
                StopEngineSFX();
                break;

            case GameManager.GameState.Countdown:
                Debug.Log($"[AudioManager] Masuk Countdown | bgmSource={(bgmSource != null)} | sfxSource={(sfxSource != null)} | clip={(sfxCountdown != null)}");
                PlayBGM(bgmInGame);
                PlaySFX(sfxCountdown);
                SetEngineState(sfxEngineIdle);
                break;

            case GameManager.GameState.Gameplay:
                PlayBGM(bgmInGame);
                SetEngineState(sfxEngineIdle);
                break;

            case GameManager.GameState.GameOver:
                StopEngineSFX();
                bool isWin = raceManager != null && raceManager.FinalResult == RaceManager.RaceResult.Win;
                PlayBGM(isWin ? bgmVictory : bgmLoss);
                break;
        }
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(sfxButtonClick);
    }

    public void PlayPlayButtonSFX()
    {
        PlaySFX(sfxButtonClick);
        PlaySFX(sfxPlay);
    }

    public void PlayBoostSFX()
    {
        PlaySFX(sfxBoost);
    }

    public void PlayDamageSFX()
    {
        PlaySFX(sfxDamage);
    }

    public void PlayExplosionSFX()
    {
        PlaySFX(sfxExplosion);
    }

    public void PlayWarningSFX()
    {
        PlaySFX(sfxWarning);
    }

    public void UpdateVehicleDrivingSFX(bool isGasPressed, bool isBrakePressed, bool isGameplayActive)
    {
        if (!isGameplayActive)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Countdown)
            {
                SetEngineState(sfxEngineIdle);
            }
            else
            {
                StopEngineSFX();
            }
            return;
        }

        if (isBrakePressed)
        {
            SetEngineState(sfxBrake);
        }
        else if (isGasPressed)
        {
            SetEngineState(sfxEngineAccel);
        }
        else
        {
            SetEngineState(sfxEngineIdle);
        }
    }

    private void SetEngineState(AudioClip targetClip)
    {
        if (engineSource == null || targetClip == null) return;

        if (currentEngineClip == targetClip && engineSource.isPlaying) return;

        currentEngineClip = targetClip;
        engineSource.clip = targetClip;
        engineSource.Play();
    }

    private void StopEngineSFX()
    {
        currentEngineClip = null;
        if (engineSource != null && engineSource.isPlaying)
        {
            engineSource.Stop();
        }
    }
}