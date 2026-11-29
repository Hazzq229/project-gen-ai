using System;
using System.Collections;
using UnityEngine;

public class BoostSystem : MonoBehaviour
{
    [Header("Boost Settings")]
    [SerializeField] private int maxBoostUnits = 3;
    [SerializeField] private float boostDuration = 3.0f;
    [SerializeField] private float boostSpeedMultiplier = 1.5f;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    [Header("VFX - Boost Activation")]
    [SerializeField] private GameObject boostAnimObject;
    [SerializeField] private ParticleSystem boostExhaustParticles;

    private int currentBoostUnits = 0;
    private Coroutine activeBoostCoroutine;

    public int CurrentBoostUnits => currentBoostUnits;
    public bool IsBoostActive { get; private set; } = false;

    public event Action<int> OnBoostChanged;
    public event Action OnBoostActivated;
    public event Action OnBoostDeactivated;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            TryActivateBoost();
        }
    }

    public bool AddBoost()
    {
        if (currentBoostUnits < maxBoostUnits)
        {
            currentBoostUnits++;
            OnBoostChanged?.Invoke(currentBoostUnits);
            return true;
        }
        return false;
    }

    public void TryActivateBoost()
    {
        // Hanya bisa diaktifkan pada state Gameplay
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Gameplay)
        {
            return;
        }

        if (currentBoostUnits <= 0)
        {
            Debug.Log("[BoostSystem] Boost gagal aktif: Inventaris kosong.");
            return;
        }

        if (IsBoostActive)
        {
            // Jika sedang boost, perbarui/perpanjang durasi
            if (activeBoostCoroutine != null) StopCoroutine(activeBoostCoroutine);
            currentBoostUnits--;
            OnBoostChanged?.Invoke(currentBoostUnits);
            activeBoostCoroutine = StartCoroutine(BoostRoutine());
            return;
        }

        currentBoostUnits--;
        OnBoostChanged?.Invoke(currentBoostUnits);
        activeBoostCoroutine = StartCoroutine(BoostRoutine());
    }

    private IEnumerator BoostRoutine()
    {
        IsBoostActive = true;
        OnBoostActivated?.Invoke();

        if (playerController != null)
        {
            playerController.SetBoostMultiplier(boostSpeedMultiplier);
        }

        Debug.Log($"[BoostSystem] Boost Aktif! Multiplier: {boostSpeedMultiplier}x selama {boostDuration}s.");

        if (boostAnimObject != null) boostAnimObject.SetActive(true);
        if (boostExhaustParticles != null && !boostExhaustParticles.isPlaying) boostExhaustParticles.Play();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBoostSFX();
        }

        yield return new WaitForSeconds(boostDuration);

        DeactivateBoost();
    }

    private void DeactivateBoost()
    {
        IsBoostActive = false;
        if (boostAnimObject != null) boostAnimObject.SetActive(false);
        if (boostExhaustParticles != null && boostExhaustParticles.isPlaying) boostExhaustParticles.Stop();
        if (playerController != null)
        {
            playerController.SetBoostMultiplier(1.0f);
        }
        OnBoostDeactivated?.Invoke();
        Debug.Log("[BoostSystem] Boost Berakhir. Kecepatan kembali normal.");
    }

    public void ResetBoost()
    {
        if (activeBoostCoroutine != null)
        {
            StopCoroutine(activeBoostCoroutine);
            activeBoostCoroutine = null;
        }

        IsBoostActive = false;
        currentBoostUnits = 0;

        if (boostAnimObject != null) boostAnimObject.SetActive(false);
        if (boostExhaustParticles != null && boostExhaustParticles.isPlaying) boostExhaustParticles.Stop();

        if (playerController != null)
        {
            playerController.SetBoostMultiplier(1.0f);
        }

        OnBoostChanged?.Invoke(currentBoostUnits);
    }
}