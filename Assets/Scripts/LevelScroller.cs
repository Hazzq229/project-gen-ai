using UnityEngine;

public class LevelScroller : MonoBehaviour
{
    public PlayerController player;
    public Renderer backgroundRenderer;
    public float scrollMultiplier = 0.05f;

    private float currentOffset;

    void Update()
    {
        if (player != null && backgroundRenderer != null)
        {
            // Tambahkan offset berdasarkan kecepatan pemain
            currentOffset += player.currentSpeed * scrollMultiplier * Time.deltaTime;

            // Terapkan ke material (pastikan Wrap Mode pada tekstur adalah Repeat)
            backgroundRenderer.material.mainTextureOffset = new Vector2(0, currentOffset);
        }
    }
}
