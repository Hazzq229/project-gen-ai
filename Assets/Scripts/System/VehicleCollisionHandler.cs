using UnityEngine;
using System.Collections;

public class VehicleCollisionHandler : MonoBehaviour
{
    [Header("Knockback & Invulnerability Settings")]
    [SerializeField] private float knockbackForce = 2.5f;
    [SerializeField] private float knockbackDuration = 0.15f;
    [SerializeField] private float invulnerabilityDuration = 1.2f;
    [SerializeField] private bool resetCenterOnCrash = true;

    [Header("Damage & Slowdown Settings")]
    [SerializeField] private int collisionDamage = 1;
    [SerializeField] private float speedPenalty = 15f;

    private bool isKnockbacking = false;
    private bool isInvulnerable = false;
    private VehicleHealth vehicleHealth;
    private PlayerController playerController;
    private Collider2D playerCollider;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        vehicleHealth = GetComponent<VehicleHealth>();
        playerController = GetComponent<PlayerController>();
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isInvulnerable) return;

        if (other.CompareTag("Enemy") || other.GetComponent<EnemyController>() != null)
        {
            if (vehicleHealth != null && !vehicleHealth.IsDead)
            {
                vehicleHealth.TakeDamage(collisionDamage);
            }

            if (playerController != null)
            {
                playerController.ApplySpeedPenalty(speedPenalty);
            }

            StartCoroutine(InvulnerabilityRoutine());

            if (!isKnockbacking)
            {
                StartCoroutine(ApplyKnockback(other.transform.position));
            }
        }
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        if (playerCollider != null) playerCollider.enabled = false;

        float elapsed = 0f;
        while (elapsed < invulnerabilityDuration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (playerCollider != null) playerCollider.enabled = true;
        isInvulnerable = false;
    }

    private IEnumerator ApplyKnockback(Vector3 enemyPosition)
    {
        isKnockbacking = true;

        Vector3 startPos = transform.position;
        Vector3 pushDirection = (startPos - enemyPosition).normalized;
        Vector3 targetPos = startPos + (pushDirection * knockbackForce);

        if (resetCenterOnCrash)
        {
            targetPos.x = 0f;
        }
        else
        {
            targetPos.x = Mathf.Clamp(targetPos.x, -4f, 4f);
        }

        float elapsed = 0f;
        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, targetPos, elapsed / knockbackDuration);
            yield return null;
        }

        transform.position = targetPos;
        isKnockbacking = false;
    }

    public void ResetCollisionState()
    {
        StopAllCoroutines();
        isKnockbacking = false;
        isInvulnerable = false;
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (playerCollider != null) playerCollider.enabled = true;
    }
}