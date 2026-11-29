using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Speed & Acceleration Setup")]
    [Tooltip("Laju peningkatan kecepatan saat menahan tombol gas (W).")]
    [SerializeField] private float acceleration = 15f;

    [Tooltip("Laju pengurangan kecepatan saat menekan tombol rem (S) atau W+S bersamaan.")]
    [SerializeField] private float brakeDeceleration = 25f;

    [Tooltip("Laju perlambatan alami saat tidak ada input gas maupun rem.")]
    [SerializeField] private float coastingDeceleration = 10f;

    [Tooltip("Batas kecepatan maksimum normal kendaraan.")]
    [SerializeField] private float maxSpeed = 50f;

    [Header("Horizontal Movement Setup")]
    [Tooltip("Kecepatan pergerakan horizontal ke kiri (A) dan kanan (D).")]
    [SerializeField] private float horizontalMoveSpeed = 12f;

    [Tooltip("Batas minimum posisi X (sisi kiri lintasan).")]
    [SerializeField] private float leftBoundary = -4f;

    [Tooltip("Batas maksimum posisi X (sisi kanan lintasan).")]
    [SerializeField] private float rightBoundary = 4f;

    [Header("VFX - Tire Smoke")]
    [SerializeField] private ParticleSystem[] tireSmokeSystems;
    [SerializeField] private float maxSmokeEmissionRate = 25f;

    public float CurrentSpeed { get; private set; }

    private float boostMaxSpeedMultiplier = 1.0f;
    private Vector3 initialPosition;
    private bool bufferedGasInput = false;

    private void Awake()
    {
        initialPosition = transform.position;
    }

    private void Update()
    {
        // Selama countdown, buffer input gas W
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.Countdown)
        {
            bufferedGasInput = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
            CurrentSpeed = 0f;
            return;
        }

        // Kunci input jika bukan dalam state Gameplay
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Gameplay)
        {
            CurrentSpeed = 0f;
            return;
        }

        HandleLongitudinalMovement();
        HandleHorizontalMovement();
        UpdateTireSmoke();
    }

    public void SetBoostMultiplier(float multiplier)
    {
        boostMaxSpeedMultiplier = Mathf.Max(1.0f, multiplier);
    }

    private void HandleLongitudinalMovement()
    {
        bool isPressingGas = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || bufferedGasInput;
        bool isPressingBrake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool isPlaying = GameManager.Instance == null || GameManager.Instance.CurrentState == GameManager.GameState.Gameplay;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.UpdateVehicleDrivingSFX(isPressingGas, isPressingBrake, isPlaying);
        }

        // Reset buffer setelah digunakan pertama kali
        bufferedGasInput = false;

        float effectiveMaxSpeed = maxSpeed * boostMaxSpeedMultiplier;

        if (isPressingGas && isPressingBrake)
        {
            ApplyDeceleration(brakeDeceleration);
        }
        else if (isPressingGas)
        {
            CurrentSpeed += acceleration * Time.deltaTime;
            if (CurrentSpeed > effectiveMaxSpeed)
            {
                CurrentSpeed = effectiveMaxSpeed;
            }
        }
        else if (isPressingBrake)
        {
            ApplyDeceleration(brakeDeceleration);
        }
        else
        {
            ApplyDeceleration(coastingDeceleration);
        }
    }

    private void ApplyDeceleration(float rate)
    {
        if (CurrentSpeed > 0f)
        {
            CurrentSpeed -= rate * Time.deltaTime;
            if (CurrentSpeed < 0f)
            {
                CurrentSpeed = 0f;
            }
        }
    }

    /// <summary>
    /// Mengurangi kecepatan kendaraan secara instan saat menabrak sesuatu (misal: musuh).
    /// </summary>
    public void ApplySpeedPenalty(float penaltyAmount)
    {
        CurrentSpeed -= penaltyAmount;
        if (CurrentSpeed < 0f)
        {
            CurrentSpeed = 0f;
        }
    }

    private void HandleHorizontalMovement()
    {
        float horizontalInput = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            horizontalInput -= 1f;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            horizontalInput += 1f;
        }

        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            Vector3 currentPosition = transform.position;
            currentPosition.x += horizontalInput * horizontalMoveSpeed * Time.deltaTime;
            currentPosition.x = Mathf.Clamp(currentPosition.x, leftBoundary, rightBoundary);
            transform.position = currentPosition;
        }
    }

    public void ResetPlayer()
    {
        transform.position = initialPosition;
        CurrentSpeed = 0f;
        boostMaxSpeedMultiplier = 1.0f;
        bufferedGasInput = false;
    }

    private void UpdateTireSmoke()
    {
        if (tireSmokeSystems == null || tireSmokeSystems.Length == 0) return;

        bool isGameplay = GameManager.Instance == null || GameManager.Instance.CurrentState == GameManager.GameState.Gameplay;
        float speedRatio = isGameplay && maxSpeed > 0f ? Mathf.Clamp01(CurrentSpeed / maxSpeed) : 0f;
        float targetRate = speedRatio * maxSmokeEmissionRate;

        for (int i = 0; i < tireSmokeSystems.Length; i++)
        {
            ParticleSystem ps = tireSmokeSystems[i];
            if (ps == null) continue;

            var emission = ps.emission;
            emission.rateOverTime = targetRate;

            if (targetRate > 0.1f && !ps.isPlaying) ps.Play();
            else if (targetRate <= 0.1f && ps.isPlaying) ps.Stop();
        }
    }
}