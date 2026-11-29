using System.Collections.Generic;
using UnityEngine;

public class OpponentSpawner : MonoBehaviour
{
    [Header("Encounter List")]
    [SerializeField] private List<RaceEncounterData> encounters = new List<RaceEncounterData>();

    [Header("Spawn Position Sync")]
    [SerializeField] private float spawnAheadOffset = 200f;

    private RaceManager raceManager;
    private HashSet<int> spawnedIndices = new HashSet<int>();
    private List<GameObject> activeSpawnedEnemies = new List<GameObject>();

    private void Start()
    {
        raceManager = FindAnyObjectByType<RaceManager>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Gameplay)
        {
            return;
        }

        if (raceManager == null) return;

        float playerProg = raceManager.PlayerProgress;

        for (int i = 0; i < encounters.Count; i++)
        {
            if (!spawnedIndices.Contains(i))
            {
                if (playerProg >= encounters[i].spawnDistance)
                {
                    SpawnEnemy(encounters[i]);
                    spawnedIndices.Add(i);
                }
            }
        }
    }

    private void SpawnEnemy(RaceEncounterData data)
    {
        if (data.enemyPrefab == null) return;

        Vector3 spawnPos = new Vector3(data.horizontalLane, transform.position.y + 15f, 0f);
        GameObject enemyObj = Instantiate(data.enemyPrefab, spawnPos, Quaternion.identity);
        activeSpawnedEnemies.Add(enemyObj);

        EnemyController enemyCtrl = enemyObj.GetComponent<EnemyController>();
        if (enemyCtrl != null)
        {
            enemyCtrl.ApplyEncounterData(data.enemyID, data.forwardSpeed, data.scoreReward, data.isProgressBlocker, data.spawnDistance);
        }

        VehicleHealth enemyHealth = enemyObj.GetComponent<VehicleHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.SetMaxHealthAndCurrent(data.health);
        }

        if (raceManager != null)
        {
            string id = string.IsNullOrEmpty(data.enemyID) ? $"{data.enemyType}_{data.spawnDistance}" : data.enemyID;
            raceManager.RegisterDynamicParticipant(
                id,
                data.enemyType.ToString(),
                data.forwardSpeed,
                data.isProgressBlocker,
                data.spawnDistance,
                spawnAheadOffset
            );
        }
    }

    public void ResetSpawner()
    {
        spawnedIndices.Clear();
        foreach (var enemy in activeSpawnedEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        activeSpawnedEnemies.Clear();
    }
}