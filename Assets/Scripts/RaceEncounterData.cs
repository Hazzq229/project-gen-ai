using UnityEngine;

[CreateAssetMenu(fileName = "NewRaceEncounter", menuName = "ScrapRushArena/Race Encounter Data")]
public class RaceEncounterData : ScriptableObject
{
    public enum EnemyType { ScavengerRacer, SpikeRaider }

    [Header("Encounter Configuration")]
    [Tooltip("Jarak balapan saat lawan ini dijadwalkan muncul.")]
    public float spawnDistance = 150f;

    [Tooltip("Prefab GameObject lawan.")]
    public GameObject enemyPrefab;

    [Tooltip("Penanda Identitas lawan.")]
    public string enemyID;

    [Tooltip("Jenis kendaraan lawan.")]
    public EnemyType enemyType = EnemyType.ScavengerRacer;

    [Tooltip("Posisi koordinat X awal saat spawn.")]
    public float horizontalLane = 0f;

    [Tooltip("Kecepatan maju efektif lawan.")]
    public float forwardSpeed = 40f;

    [Tooltip("Jumlah HP awal lawan.")]
    public int health = 2;

    [Tooltip("Jumlah skor yang diberikan saat lawan dihancurkan.")]
    public int scoreReward = 500;

    [Tooltip("Apakah lawan ini dapat membatasi progress pemain (Blocker)?")]
    public bool isProgressBlocker = false;
}