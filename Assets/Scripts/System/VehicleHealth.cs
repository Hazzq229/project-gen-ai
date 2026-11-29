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

    [Header("VFX - Vehicle Destruction")]
    [SerializeField] private GameObject destructionVFXPrefab;

    [Header("Death Delay Settings")]
    [SerializeField] private float playerGameOverDelay = 1.2f;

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

        AudioManager.Instance.PlayDamageSFX();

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

        AudioManager.Instance.PlayExplosionSFX();
        if (destructionVFXPrefab != null)
        {
            Instantiate(destructionVFXPrefab, transform.position, Quaternion.identity);
        }

        if (CompareTag("Player") || GetComponent<PlayerController>() != null)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            StartCoroutine(DelayedPlayerGameOver());
        }
    }

    private System.Collections.IEnumerator DelayedPlayerGameOver()
    {
        yield return new WaitForSeconds(playerGameOverDelay);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver(false);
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

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        OnHealthChanged?.Invoke(currentHP);
    }
}