using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [Tooltip("Jarak jangkauan tembakan Raycast ke samping.")]
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private int attackScoreReward = 100;
    [SerializeField] private float attackCooldown = 0.5f;

    [Header("Target Layer")]
    [Tooltip("PILIH LAYER 'Enemy' DI INSPECTOR!")]
    [SerializeField] private LayerMask enemyLayer;

    [Header("Double Tap Settings")]
    [SerializeField] private float doubleTapThreshold = 0.3f;

    [Header("Visual Effects")]
    [Tooltip("Durasi kemunculan garis laser serangan di Game View.")]
    [SerializeField] private float lineDisplayDuration = 0.15f;

    [Header("VFX - Metal Impact")]
    [SerializeField] private GameObject metalImpactPrefab;


    private float lastLeftTapTime = -999f;
    private float lastRightTapTime = -999f;
    private float nextAttackTime = 0f;
    private LineRenderer lineRenderer;

    private void Awake()
    {
        // Menyiapkan LineRenderer secara otomatis jika belum ada
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        ConfigureLineRenderer();
    }

    private void Start()
    {
        // Peringatan jika LayerMask belum diatur di Inspector
        if (enemyLayer == 0)
        {
            Debug.LogWarning("[PlayerCombat] PERHATIAN: 'Enemy Layer' di Inspector masih berstatus 'Nothing'! Harap pilih Layer 'Enemy'.");
        }
    }

    private void ConfigureLineRenderer()
    {
        lineRenderer.startWidth = 0.08f;
        lineRenderer.endWidth = 0.08f;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.enabled = false;

        // Gunakan Material default bawaan Unity agar garis terlihat terang
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.red;
        lineRenderer.endColor = Color.yellow;
    }

    private void Update()
    {
        DrawAlwaysVisibleRaycasts();
        HandleInput();
    }

    private void DrawAlwaysVisibleRaycasts()
    {
        Vector3 origin = transform.position;

        // Tampilkan garis Raycast di Scene View (Kiri & Kanan)
        Debug.DrawRay(origin, Vector2.left * attackRange, Color.red);
        Debug.DrawRay(origin, Vector2.right * attackRange, Color.red);

        // Tampilkan garis LineRenderer di Game View (Kiri & Kanan)
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, origin + (Vector3.left * attackRange));
            lineRenderer.SetPosition(1, origin + (Vector3.right * attackRange));
        }
    }

    private void HandleInput()
    {
        if (Time.time < nextAttackTime) return;

        // Deteksi Double Tap A / Left Arrow
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (Time.time - lastLeftTapTime <= doubleTapThreshold)
            {
                ExecuteAttack(Vector2.left);
                lastLeftTapTime = -999f;
                return;
            }
            lastLeftTapTime = Time.time;
        }

        // Deteksi Double Tap D / Right Arrow
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (Time.time - lastRightTapTime <= doubleTapThreshold)
            {
                ExecuteAttack(Vector2.right);
                lastRightTapTime = -999f;
                return;
            }
            lastRightTapTime = Time.time;
        }
    }

    private void ExecuteAttack(Vector2 attackDirection)
    {
        nextAttackTime = Time.time + attackCooldown;

        Vector2 origin = transform.position;
        Vector2 targetPoint = origin + (attackDirection * attackRange);

        // Pancarkan Raycast2D
        RaycastHit2D hit = Physics2D.Raycast(origin, attackDirection, attackRange, enemyLayer);

        // Visualisasi garis di Scene View
        Debug.DrawRay(origin, attackDirection * attackRange, Color.red, 0.5f);

        if (hit.collider != null)
        {
            targetPoint = hit.point; // Garis visual berhenti tepat di titik benturan
            VehicleHealth enemyHealth = hit.collider.GetComponent<VehicleHealth>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                enemyHealth.TakeDamage(attackDamage);
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.AddScore(attackScoreReward);
                }
                Debug.Log($"[PlayerCombat] Raycast MENGENAI: {hit.collider.name}! Damage diberikan.");

                if (metalImpactPrefab != null)
                {
                    Instantiate(metalImpactPrefab, hit.point, Quaternion.identity);
                }
            }
        }
        else
        {
            Debug.Log($"[PlayerCombat] Serangan ke {attackDirection} MELESET (Tidak ada Collider pada Layer '{LayerMask.LayerToName(Mathf.RoundToInt(Mathf.Log(enemyLayer.value, 2)))}').");
        }

        // Tampilkan garis visual di Game View
        StartCoroutine(ShowAttackLineRoutine(origin, targetPoint));
    }

    private IEnumerator ShowAttackLineRoutine(Vector3 start, Vector3 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        lineRenderer.enabled = true;

        yield return new WaitForSeconds(lineDisplayDuration);

        lineRenderer.enabled = false;
    }
}