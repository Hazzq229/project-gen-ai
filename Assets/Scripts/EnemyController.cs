using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Configuration")]
    [SerializeField] private string enemyID;
    [SerializeField] private string enemyName = "Scavenger Racer";
    [SerializeField] private float forwardSpeed = 40f;
    [SerializeField] private int scoreReward = 300;
    [SerializeField] private bool isBlocker = false;

    private RaceManager raceManager;
    private PlayerController playerController;
    private VehicleHealth vehicleHealth;
    private EnemyProgressBlocker progressBlocker;
    private bool isRegistered = false;
    private bool isDestroyed = false;

    public string EnemyID => enemyID;
    public float ForwardSpeed => forwardSpeed;
    public bool IsBlocker => isBlocker;

    private void Awake()
    {
        vehicleHealth = GetComponent<VehicleHealth>();
        progressBlocker = GetComponent<EnemyProgressBlocker>();
        if (string.IsNullOrEmpty(enemyID))
        {
            enemyID = System.Guid.NewGuid().ToString();
        }
    }

    private void Start()
    {
        raceManager = FindObjectOfType<RaceManager>();
        playerController = FindObjectOfType<PlayerController>();

        if (raceManager != null)
        {
            raceManager.RegisterDynamicParticipant(enemyID, enemyName, forwardSpeed, isBlocker);
            isRegistered = true;
        }

        if (vehicleHealth != null)
        {
            vehicleHealth.OnVehicleDestroyed += HandleDestruction;
        }
    }

    private void Update()
    {
        if (isDestroyed || raceManager == null || playerController == null) return;

        // Jangan gerakkan posisi visual jika balapan tidak sedang aktif
        if (raceManager.CurrentRaceState != RaceManager.RaceState.Racing) return;

        // Hitung selisih kecepatan relatif antara kecepatan pemain dan kecepatan musuh.
        // Jika pemain melaju lebih cepat dari musuh, musuh harus bergerak turun ke bawah layar (mendekati pemain / tersusul).
        // Jika musuh melaju lebih cepat, musuh bergerak naik ke atas layar (menjauh).
        float playerSpeed = playerController.CurrentSpeed;
        float relativeSpeed = forwardSpeed - playerSpeed;

        // Gerakkan posisi vertikal transform musuh berdasarkan kecepatan relatif
        float moveDelta = relativeSpeed * Time.deltaTime;
        transform.Translate(Vector3.up * moveDelta, Space.World);
    }

    public void ApplyEncounterData(string id, float speed, int reward, bool blocker)
    {
        enemyID = id;
        forwardSpeed = speed;
        scoreReward = reward;
        isBlocker = blocker;
    }

    private void HandleDestruction()
    {
        if (isDestroyed) return;
        isDestroyed = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreReward);
        }

        BoostSystem boostSys = FindObjectOfType<BoostSystem>();
        if (boostSys != null)
        {
            boostSys.AddBoost();
        }

        if (raceManager != null)
        {
            raceManager.MarkParticipantFinished(enemyID);
        }

        if (progressBlocker != null)
        {
            progressBlocker.ReleaseBlockade();
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 0.5f);
    }

    private void OnDestroy()
    {
        if (vehicleHealth != null)
        {
            vehicleHealth.OnVehicleDestroyed -= HandleDestruction;
        }
    }
}