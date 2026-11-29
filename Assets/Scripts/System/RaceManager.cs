using System;
using System.Collections.Generic;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public enum RaceState
    {
        NotStarted,
        Racing,
        Finished
    }

    public enum RaceResult
    {
        None,
        Win,
        Lose
    }

    [System.Serializable]
    public class Participant
    {
        public string participantID;
        public string participantName;
        public bool isPlayer;
        public float aiForwardSpeed = 45f;
        [Tooltip("Jarak start awal peserta (0 untuk pemain, >0 untuk AI agar pemain mulai dari belakang).")]
        public float initialProgress = 0f;

        public float currentProgress = 0f;
        [HideInInspector] public bool isFinished = false;
        [HideInInspector] public float finishTimestamp = float.MaxValue;
        [HideInInspector] public int currentRank = 1;
    }

    [Header("Race Configuration")]
    [SerializeField] private float finishDistance = 1000f;
    [SerializeField] private float raceDuration = 180f;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    [Header("Participants Setup")]
    [SerializeField] private List<Participant> participants = new List<Participant>();

    public RaceState CurrentRaceState { get; private set; } = RaceState.NotStarted;
    public RaceResult FinalResult { get; private set; } = RaceResult.None;
    public float RemainingTime { get; private set; }
    public int PlayerPosition { get; private set; } = 1;
    public float FinishDistance => finishDistance;
    public int TotalParticipants => participants != null ? participants.Count : 0;

    public float PlayerProgress
    {
        get
        {
            Participant playerPart = participants.Find(p => p.isPlayer);
            return playerPart != null ? playerPart.currentProgress : 0f;
        }
    }

    private HashSet<string> activeBlockers = new HashSet<string>();

    private void Start()
    {
        RemainingTime = raceDuration;
        ValidateParticipants();
        foreach (var p in participants)
        {
            p.currentProgress = p.isPlayer ? 0f : p.initialProgress;
            p.isFinished = false;
            p.finishTimestamp = float.MaxValue;
            p.currentRank = 1;
        }
        CalculateRanksAndPlayerPosition();
    }

    private void Update()
    {
        if (CurrentRaceState != RaceState.Racing)
        {
            return;
        }

        UpdateTimer();
        UpdateAllParticipantsProgress();
        CalculateRanksAndPlayerPosition();
        CheckRaceCompletionConditions();
    }

    public void StartRace()
    {
        CurrentRaceState = RaceState.Racing;
        Debug.Log("[RaceManager] Balapan resmi dimulai!");
    }

    private void UpdateTimer()
    {
        if (RemainingTime > 0f)
        {
            RemainingTime -= Time.deltaTime;
            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
            }
        }
    }

    private void UpdateAllParticipantsProgress()
    {
        bool isPlayerBlocked = activeBlockers.Count > 0;
        float lowestBlockerProgress = float.MaxValue;

        if (isPlayerBlocked)
        {
            foreach (var blockerId in activeBlockers)
            {
                var blockerPart = participants.Find(p => p.participantID == blockerId);
                if (blockerPart != null && blockerPart.currentProgress < lowestBlockerProgress)
                {
                    lowestBlockerProgress = blockerPart.currentProgress;
                }
            }
        }

        foreach (var participant in participants)
        {
            if (participant.isFinished) continue;

            float speedToAdd = participant.isPlayer ?
                (playerController != null ? playerController.CurrentSpeed : 0f) :
                participant.aiForwardSpeed;

            if (participant.isPlayer && isPlayerBlocked)
            {
                float targetProgress = participant.currentProgress + (speedToAdd * Time.deltaTime);
                participant.currentProgress = Mathf.Min(targetProgress, lowestBlockerProgress);
            }
            else
            {
                participant.currentProgress += speedToAdd * Time.deltaTime;
            }

            participant.currentProgress = Mathf.Clamp(participant.currentProgress, 0f, finishDistance);

            if (participant.currentProgress >= finishDistance && !participant.isFinished)
            {
                participant.isFinished = true;
                participant.finishTimestamp = raceDuration - RemainingTime;
            }
        }
    }

    private void CalculateRanksAndPlayerPosition()
    {
        if (participants == null || participants.Count == 0) return;

        participants.Sort((a, b) =>
        {
            int progressComparison = b.currentProgress.CompareTo(a.currentProgress);
            if (progressComparison != 0) return progressComparison;
            return a.finishTimestamp.CompareTo(b.finishTimestamp);
        });

        for (int i = 0; i < participants.Count; i++)
        {
            participants[i].currentRank = i + 1;
            if (participants[i].isPlayer)
            {
                PlayerPosition = participants[i].currentRank;
            }
        }
    }

    private void CheckRaceCompletionConditions()
    {
        Participant playerPart = participants.Find(p => p.isPlayer);

        // 1. Pemain mencapai finis
        if (playerPart != null && playerPart.isFinished)
        {
            bool isWin = PlayerPosition == 1;
            if (GameManager.Instance != null) GameManager.Instance.TriggerGameOver(isWin);
            else EndRace(isWin ? RaceResult.Win : RaceResult.Lose);
            return;
        }

        // 2. Waktu habis
        if (RemainingTime <= 0f)
        {
            bool isWin = PlayerPosition == 1;
            if (GameManager.Instance != null) GameManager.Instance.TriggerGameOver(isWin);
            else EndRace(isWin ? RaceResult.Win : RaceResult.Lose);
        }
    }

    public void EndRace(RaceResult result)
    {
        if (CurrentRaceState == RaceState.Finished) return;

        CurrentRaceState = RaceState.Finished;
        FinalResult = result;
        Debug.Log($"[RaceManager] Balapan Selesai! Hasil: {FinalResult}. Posisi: {PlayerPosition}/{TotalParticipants}");
    }

    public void ResetRace()
    {
        CurrentRaceState = RaceState.NotStarted;
        FinalResult = RaceResult.None;
        RemainingTime = raceDuration;
        PlayerPosition = 1;
        activeBlockers.Clear();

        participants.RemoveAll(p => !p.isPlayer);
        foreach (var p in participants)
        {
            p.currentProgress = 0f;
            p.initialProgress = 0f;
            p.isFinished = false;
            p.finishTimestamp = float.MaxValue;
            p.currentRank = 1;
        }

        ValidateParticipants();
        CalculateRanksAndPlayerPosition();
    }

    public void RegisterDynamicParticipant(
    string id,
    string name,
    float speed,
    bool blocker,
    float initialProgress = 0f,
    float aheadOffset = 0f)
    {
        float startingProgress = Mathf.Max(initialProgress, PlayerProgress + aheadOffset);
        startingProgress = Mathf.Clamp(startingProgress, 0f, finishDistance);

        Participant existing = participants.Find(p => p.participantID == id);
        if (existing == null)
        {
            participants.Add(new Participant
            {
                participantID = id,
                participantName = name,
                isPlayer = false,
                aiForwardSpeed = speed,
                initialProgress = initialProgress,
                currentProgress = startingProgress,
                isFinished = false,
                finishTimestamp = float.MaxValue,
                currentRank = 1
            });
        }
        else
        {
            existing.aiForwardSpeed = speed;
            existing.initialProgress = initialProgress;
            existing.currentProgress = startingProgress;
            existing.isFinished = false;
            existing.finishTimestamp = float.MaxValue;
        }

        CalculateRanksAndPlayerPosition();
    }

    public void RegisterBlocker(string id) => activeBlockers.Add(id);
    public void UnregisterBlocker(string id) => activeBlockers.Remove(id);

    public float GetParticipantProgress(string id)
    {
        var p = participants.Find(x => x.participantID == id);
        return p != null ? p.currentProgress : float.MaxValue;
    }

    public void MarkParticipantFinished(string id)
    {
        var p = participants.Find(x => x.participantID == id);
        if (p != null) p.isFinished = true;
    }

    private void ValidateParticipants()
    {
        if (!participants.Exists(p => p.isPlayer))
        {
            participants.Insert(0, new Participant { participantID = "player_1", participantName = "Player", isPlayer = true });
        }
    }
}