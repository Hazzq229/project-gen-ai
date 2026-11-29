using System.Collections;
using UnityEngine;

public class EnemyAttackAI : MonoBehaviour
{
    public enum AttackState { Idle, WindUp, Attack, Recovery }

    [Header("Attack Parameters")]
    [Tooltip("Jarak deteksi Raycast ke samping kiri/kanan.")]
    [SerializeField] private float detectionRange = 2.5f;
    [SerializeField] private float windUpDuration = 1.0f;
    [SerializeField] private float attackDuration = 0.5f;
    [SerializeField] private float recoveryDuration = 2.0f;

    [Header("Target Layer")]
    [Tooltip("PILIH LAYER 'Player' DI INSPECTOR!")]
    [SerializeField] private LayerMask playerLayer;

    [Header("VFX - Attack Warning")]
    [SerializeField] private GameObject attackWarningObject;

    private AttackState currentState = AttackState.Idle;
    private VehicleHealth selfHealth;
    private float stateTimer = 0f;
    private Vector2 activeAttackDirection = Vector2.left;
    private LineRenderer lineRenderer;

    public AttackState CurrentState => currentState;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }

        ConfigureLineRenderer();
    }

    private void Start()
    {
        selfHealth = GetComponent<VehicleHealth>();

        if (playerLayer == 0)
        {
            Debug.LogWarning($"[EnemyAttackAI] PERHATIAN pada {gameObject.name}: 'Player Layer' di Inspector masih berstatus 'Nothing'! Harap pilih Layer 'Player'.");
        }
    }

    private void ConfigureLineRenderer()
    {
        lineRenderer.startWidth = 0.06f;
        lineRenderer.endWidth = 0.06f;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        lineRenderer.enabled = false;

        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.yellow;
        lineRenderer.endColor = Color.red;
    }

    private void Update()
    {
        if (selfHealth != null && selfHealth.IsDead)
        {
            lineRenderer.enabled = false;
            if (attackWarningObject != null) attackWarningObject.SetActive(false);
            return;
        }

        DrawAlwaysVisibleRaycasts();

        switch (currentState)
        {
            case AttackState.Idle:
                CheckPlayerWithRaycast();
                break;
            case AttackState.WindUp:
                stateTimer -= Time.deltaTime;
                // Kedip garis indikator Wind-Up di Game View
                DrawVisualRay(transform.position, (Vector2)transform.position + (activeAttackDirection * detectionRange), Color.yellow);
                if (stateTimer <= 0f)
                {
                    EnterAttackState();
                }
                break;
            case AttackState.Attack:
                stateTimer -= Time.deltaTime;
                PerformHitCheckWithRaycast();
                if (stateTimer <= 0f)
                {
                    EnterRecoveryState();
                }
                break;
            case AttackState.Recovery:
                lineRenderer.enabled = false;
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    currentState = AttackState.Idle;
                }
                break;
        }
    }

    private void DrawAlwaysVisibleRaycasts()
    {
        Vector3 origin = transform.position;

        // Garis berubah menjadi Merah saat menyerang (Attack), dan Kuning pada state lainnya
        Color rayColor = (currentState == AttackState.Attack) ? Color.red : Color.yellow;

        // Tampilkan garis Raycast di Scene View
        Debug.DrawRay(origin, Vector2.left * detectionRange, rayColor);
        Debug.DrawRay(origin, Vector2.right * detectionRange, rayColor);

        // Tampilkan garis LineRenderer di Game View
        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.startColor = rayColor;
            lineRenderer.endColor = rayColor;
            lineRenderer.SetPosition(0, origin + (Vector3.left * detectionRange));
            lineRenderer.SetPosition(1, origin + (Vector3.right * detectionRange));
        }
    }


    private void CheckPlayerWithRaycast()
    {
        Vector2 origin = transform.position;

        RaycastHit2D hitLeft = Physics2D.Raycast(origin, Vector2.left, detectionRange, playerLayer);
        RaycastHit2D hitRight = Physics2D.Raycast(origin, Vector2.right, detectionRange, playerLayer);

        // Visualisasi garis deteksi di Scene View
        Debug.DrawRay(origin, Vector2.left * detectionRange, Color.yellow);
        Debug.DrawRay(origin, Vector2.right * detectionRange, Color.yellow);

        if (hitLeft.collider != null)
        {
            activeAttackDirection = Vector2.left;
            EnterWindUpState();
        }
        else if (hitRight.collider != null)
        {
            activeAttackDirection = Vector2.right;
            EnterWindUpState();
        }
    }

    private void EnterWindUpState()
    {
        currentState = AttackState.WindUp;
        stateTimer = windUpDuration;
        Debug.Log($"[EnemyAttackAI] {gameObject.name} mendeteksi Pemain via Raycast! Memasuki Wind-Up.");
        AudioManager.Instance.PlayWarningSFX();
        if (attackWarningObject != null) attackWarningObject.SetActive(true);
    }

    private void EnterAttackState()
    {
        currentState = AttackState.Attack;
        stateTimer = attackDuration;
        Debug.Log($"[EnemyAttackAI] {gameObject.name} menyerang ke arah {activeAttackDirection}!");
        if (attackWarningObject != null) attackWarningObject.SetActive(false);
    }

    private void PerformHitCheckWithRaycast()
    {
        Vector2 origin = transform.position;
        RaycastHit2D hit = Physics2D.Raycast(origin, activeAttackDirection, detectionRange, playerLayer);

        Vector2 endPoint = origin + (activeAttackDirection * detectionRange);
        if (hit.collider != null) endPoint = hit.point;

        DrawVisualRay(origin, endPoint, Color.red);

        if (hit.collider != null)
        {
            PlayerDodge dodge = hit.collider.GetComponent<PlayerDodge>();
            VehicleHealth playerHealth = hit.collider.GetComponent<VehicleHealth>();

            if (dodge != null && dodge.IsDodging)
            {
                Debug.Log("[EnemyAttackAI] Serangan Meleset karena Pemain sedang Dodge!");
            }
            else if (playerHealth != null && !playerHealth.IsDead)
            {
                playerHealth.TakeDamage(1);
                Debug.Log("[EnemyAttackAI] Serangan MENGENAI Pemain! -1 HP.");
                currentState = AttackState.Recovery;
                stateTimer = recoveryDuration;
            }
        }
    }

    private void DrawVisualRay(Vector3 start, Vector3 end, Color color)
    {
        lineRenderer.enabled = true;
        lineRenderer.startColor = color;
        lineRenderer.endColor = color;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
    }

    private void EnterRecoveryState()
    {
        lineRenderer.enabled = false;
        currentState = AttackState.Recovery;
        stateTimer = recoveryDuration;
        Debug.Log($"[EnemyAttackAI] {gameObject.name} memasuki fase Recovery.");

        if (attackWarningObject != null) attackWarningObject.SetActive(false);
    }
}