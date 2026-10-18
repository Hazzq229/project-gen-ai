using System;
using UnityEngine;
using System.Collections;

public class VehicleHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    private int currentHP;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damageFlashColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;
    private Color originalColor;

    public bool IsDead { get; private set; } = false;

    public event Action<int> OnHealthChanged;
    public event Action OnVehicleDestroyed;

    private void Awake()
    {
        currentHP = maxHealth;
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        currentHP -= amount;
        currentHP = Mathf.Max(0, currentHP);
        OnHealthChanged?.Invoke(currentHP);

        if (spriteRenderer != null)
        {
            StartCoroutine(FlashRoutine());
        }

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.color = damageFlashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;
        OnVehicleDestroyed?.Invoke();

        if (CompareTag("Player") || GetComponent<PlayerController>() != null)
        {
            if (GameManager.Instance != null)
            {
                Debug.Log("[VehicleHealth] Nyawa pemain habis! Memicu Game Over (Kalah).");
                GameManager.Instance.TriggerGameOver(false); // false = Kalah
            }
        }
    }

    public void SetMaxHealthAndCurrent(int hp)
    {
        maxHealth = hp;
        currentHP = hp;
        OnHealthChanged?.Invoke(currentHP);
    }

    public void ResetHealth()
    {
        currentHP = maxHealth;
        IsDead = false;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        OnHealthChanged?.Invoke(currentHP);
    }
}