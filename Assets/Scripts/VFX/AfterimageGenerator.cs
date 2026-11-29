using System.Collections;
using UnityEngine;

public class AfterimageGenerator : MonoBehaviour
{
    [Header("Afterimage Settings")]
    [SerializeField] private float spawnInterval = 0.04f;
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private Color afterimageColor = new Color(0f, 0.95f, 1f, 0.75f);
    [SerializeField] private int sortingOrderOffset = -1;

    private SpriteRenderer sourceRenderer;
    private Coroutine spawnRoutine;

    private void Awake()
    {
        sourceRenderer = GetComponent<SpriteRenderer>();
    }

    public void StartAfterimages(float duration)
    {
        if (sourceRenderer == null) return;
        if (spawnRoutine != null) StopCoroutine(spawnRoutine);
        spawnRoutine = StartCoroutine(SpawnLoop(duration));
    }

    public void StopAfterimages()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop(float totalDuration)
    {
        float elapsed = 0f;
        while (elapsed < totalDuration)
        {
            CreateGhost();
            yield return new WaitForSeconds(spawnInterval);
            elapsed += spawnInterval;
        }
    }

    private void CreateGhost()
    {
        GameObject ghost = new GameObject("DodgeAfterimage");
        ghost.transform.position = transform.position;
        ghost.transform.rotation = transform.rotation;
        ghost.transform.localScale = transform.localScale;

        SpriteRenderer ghostSR = ghost.AddComponent<SpriteRenderer>();
        ghostSR.sprite = sourceRenderer.sprite;
        ghostSR.flipX = sourceRenderer.flipX;
        ghostSR.flipY = sourceRenderer.flipY;
        ghostSR.sortingLayerID = sourceRenderer.sortingLayerID;
        ghostSR.sortingOrder = sourceRenderer.sortingOrder + sortingOrderOffset;
        ghostSR.color = afterimageColor;

        StartCoroutine(FadeAndDestroy(ghost, ghostSR));
    }

    private IEnumerator FadeAndDestroy(GameObject ghost, SpriteRenderer ghostSR)
    {
        float t = 0f;
        Color startCol = ghostSR.color;
        while (t < fadeDuration)
        {
            if (ghost == null) yield break;
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(startCol.a, 0f, t / fadeDuration);
            ghostSR.color = new Color(startCol.r, startCol.g, startCol.b, alpha);
            yield return null;
        }

        if (ghost != null) Destroy(ghost);
    }
}