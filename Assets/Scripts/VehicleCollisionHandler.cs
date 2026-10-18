using UnityEngine;
using System.Collections;

public class VehicleCollisionHandler : MonoBehaviour
{
    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 2.5f;
    [SerializeField] private float knockbackDuration = 0.15f;

    [Header("Damage Settings")]
    [SerializeField] private int collisionDamage = 1;

    private bool isKnockbacking = false;
    private VehicleHealth vehicleHealth;

    private void Awake()
    {
        vehicleHealth = GetComponent<VehicleHealth>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Periksa apakah objek yang ditabrak adalah musuh (berdasarkan Tag "Enemy" atau adanya komponen EnemyController)
        if (other.CompareTag("Enemy") || other.GetComponent<EnemyController>() != null)
        {
            // 1. Kurangi HP pemain
            if (vehicleHealth != null && !vehicleHealth.IsDead)
            {
                vehicleHealth.TakeDamage(collisionDamage);
                Debug.Log("[VehicleCollisionHandler] Pemain menabrak musuh! HP berkurang.");
            }

            // 2. Berikan efek knockback jika belum aktif
            if (!isKnockbacking)
            {
                StartCoroutine(ApplyKnockback(other.transform.position));
            }
        }
    }

    private IEnumerator ApplyKnockback(Vector3 enemyPosition)
    {
        isKnockbacking = true;

        // Tentukan arah dorongan (mundur atau menjauhi posisi musuh)
        Vector3 pushDirection = (transform.position - enemyPosition).normalized;

        float elapsed = 0f;
        Vector3 startPos = transform.position;
        // Geser posisi pemain ke belakang/samping berdasarkan kekuatan knockback
        Vector3 targetPos = startPos + (pushDirection * knockbackForce);

        // Batasi agar posisi X knockback tidak keluar dari batas lintasan (-4 sampai 4)
        targetPos.x = Mathf.Clamp(targetPos.x, -4f, 4f);

        while (elapsed < knockbackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / knockbackDuration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
        isKnockbacking = false;
    }
}