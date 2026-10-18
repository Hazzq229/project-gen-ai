using UnityEngine;

public class TrackScroller : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Referensi ke script PlayerController untuk membaca kecepatan aktual.")]
    [SerializeField] private PlayerController playerController;

    [Tooltip("Daftar segmen jalan yang akan di-scroll secara vertikal.")]
    [SerializeField] private Transform[] roadSegments;

    [Header("Scrolling Configuration")]
    [Tooltip("Pengali skala visual kecepatan scrolling relatif terhadap kecepatan kendaraan.")]
    [SerializeField] private float scrollSpeedMultiplier = 1f;

    [Tooltip("Panjang vertikal murni dari satu segmen jalan dalam satuan Unity unit.")]
    [SerializeField] private float roadSegmentLength = 20f;

    [Tooltip("Batas posisi Y terbawah sebelum segmen dipindahkan ke posisi paling atas.")]
    [SerializeField] private float recycleYThreshold = -20f;

    [Header("Race Integration")]
    [Tooltip("Referensi opsional ke RaceManager untuk menghentikan scrolling saat balapan selesai.")]
    [SerializeField] private RaceManager raceManager;

    private void Update()
    {
        if (raceManager != null && raceManager.CurrentRaceState != RaceManager.RaceState.Racing)
        {
            return;
        }

        if (playerController == null || roadSegments == null || roadSegments.Length == 0)
        {
            return;
        }

        float currentSpeed = playerController.CurrentSpeed;
        float moveDistance = currentSpeed * scrollSpeedMultiplier * Time.deltaTime;

        if (moveDistance <= 0f)
        {
            return;
        }

        for (int i = 0; i < roadSegments.Length; i++)
        {
            if (roadSegments[i] == null) continue;

            // Memindahkan segmen ke bawah menyimulasikan pergerakan maju kendaraan
            roadSegments[i].Translate(Vector3.down * moveDistance, Space.World);

            // Periksa apakah segmen telah melewati threshold batas bawah
            if (roadSegments[i].position.y <= recycleYThreshold)
            {
                RecycleSegment(i);
            }
        }
    }

    private void RecycleSegment(int segmentIndex)
    {
        // Cari koordinat Y tertinggi dari seluruh segmen jalan saat ini
        float highestY = roadSegments[0].position.y;
        for (int i = 1; i < roadSegments.Length; i++)
        {
            if (roadSegments[i] != null && roadSegments[i].position.y > highestY)
            {
                highestY = roadSegments[i].position.y;
            }
        }

        // Pindahkan segmen di paling bawah tepat di atas segmen tertinggi sesuai panjang segmen
        Vector3 newPosition = roadSegments[segmentIndex].position;
        newPosition.y = highestY + roadSegmentLength;
        roadSegments[segmentIndex].position = newPosition;
    }
}