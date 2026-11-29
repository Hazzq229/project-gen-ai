using UnityEngine;

public class EnemyProgressBlocker : MonoBehaviour
{
    [SerializeField] private EnemyController enemyController;

    [Header("Visual Blockade Setup")]
    [Tooltip("Jarak vertikal minimum di depan pemain tempat blocker akan tertahan secara visual.")]
    [SerializeField] private float minVisualDistance = 1.2f;

    private RaceManager raceManager;
    private Transform playerTransform;
    private bool isBlockadeActive = true;

    private void Start()
    {
        raceManager = FindObjectOfType<RaceManager>();
        if (enemyController == null)
        {
            enemyController = GetComponent<EnemyController>();
        }

        // Cari referensi Transform pemain
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // Pendaftaran data blokade ke RaceManager
        if (enemyController != null && enemyController.IsBlocker && raceManager != null)
        {
            raceManager.RegisterBlocker(enemyController.EnemyID);
        }
    }

    private void LateUpdate()
    {
        // Jika blokade masih aktif dan musuh ini adalah blocker
        if (isBlockadeActive && enemyController != null && enemyController.IsBlocker)
        {
            ClampVisualPosition();
        }
    }

    private void ClampVisualPosition()
    {
        if (playerTransform == null) return;

        // Hitung posisi Y minimum musuh (tepat di depan pemain sesuai minVisualDistance)
        float minY = playerTransform.position.y + minVisualDistance;

        // Jika posisi Y musuh mencoba turun melewati batas visual pemain, kunci posisinya
        if (transform.position.y < minY)
        {
            Vector3 clampedPosition = transform.position;
            clampedPosition.y = minY;
            transform.position = clampedPosition;
        }
    }

    public void ReleaseBlockade()
    {
        if (!isBlockadeActive) return;
        isBlockadeActive = false;

        if (enemyController != null && raceManager != null)
        {
            raceManager.UnregisterBlocker(enemyController.EnemyID);
            Debug.Log($"[EnemyProgressBlocker] Blockade oleh {enemyController.EnemyID} dilepaskan.");
        }
    }
}