using UnityEngine;

public class PlayerPositionClamping : MonoBehaviour
{
    [Header("Clamping Settings")]
    [Tooltip("Jarak aman minimal agar bodi pemain tidak tumpang tindih dengan bodi musuh.")]
    [SerializeField] private float safetyMargin = 0.1f;

    private BoxCollider2D playerCollider;

    private void Awake()
    {
        playerCollider = GetComponent<BoxCollider2D>();
    }

    private void LateUpdate()
    {
        // Cari semua musuh yang aktif di scene berdasarkan tag atau komponen
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) return;

        Bounds playerBounds = playerCollider != null ? playerCollider.bounds : new Bounds(transform.position, new Vector3(0.8f, 1.2f, 1f));

        foreach (var enemyObj in enemies)
        {
            if (enemyObj == null) continue;

            BoxCollider2D enemyCollider = enemyObj.GetComponent<BoxCollider2D>();
            if (enemyCollider == null || !enemyCollider.enabled) continue;

            Bounds enemyBounds = enemyCollider.bounds;

            // Periksa apakah bounding box pemain bersentuhan/beririsan dengan musuh
            if (playerBounds.Intersects(enemyBounds))
            {
                ResolveOverlap(enemyBounds);
                // Perbarui bounds pemain setelah posisi dikoreksi
                playerBounds = playerCollider != null ? playerCollider.bounds : new Bounds(transform.position, new Vector3(0.8f, 1.2f, 1f));
            }
        }
    }

    private void ResolveOverlap(Bounds enemyBounds)
    {
        Vector3 playerPos = transform.position;

        // Hitung jarak tumpang tindih (overlap) pada sumbu X dan Y
        float overlapX = Mathf.Min(playerPos.x + (playerCollider != null ? playerCollider.size.x / 2f : 0.4f), enemyBounds.max.x) -
                         Mathf.Max(playerPos.x - (playerCollider != null ? playerCollider.size.x / 2f : 0.4f), enemyBounds.min.x);

        float overlapY = Mathf.Min(playerPos.y + (playerCollider != null ? playerCollider.size.y / 2f : 0.6f), enemyBounds.max.y) -
                         Mathf.Max(playerPos.y - (playerCollider != null ? playerCollider.size.y / 2f : 0.6f), enemyBounds.min.y);

        // Dorong pemain keluar dari area tumpang tindih yang paling kecil
        if (overlapX < overlapY)
        {
            // Dorong secara horizontal (kiri atau kanan)
            if (playerPos.x < enemyBounds.center.x)
            {
                playerPos.x = enemyBounds.min.x - (playerCollider != null ? playerCollider.size.x / 2f : 0.4f) - safetyMargin;
            }
            else
            {
                playerPos.x = enemyBounds.max.x + (playerCollider != null ? playerCollider.size.x / 2f : 0.4f) + safetyMargin;
            }
        }
        else
        {
            // Dorong secara vertikal (atas atau bawah)
            if (playerPos.y < enemyBounds.center.y)
            {
                playerPos.y = enemyBounds.min.y - (playerCollider != null ? playerCollider.size.y / 2f : 0.6f) - safetyMargin;
            }
            else
            {
                playerPos.y = enemyBounds.max.y + (playerCollider != null ? playerCollider.size.y / 2f : 0.6f) + safetyMargin;
            }
        }

        transform.position = playerPos;
    }
}