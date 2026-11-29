using System.Collections;
using UnityEngine;

public class PlayerDodge : MonoBehaviour
{
    [Header("Dodge Settings")]
    [SerializeField] private float dodgeDistance = 1.5f;
    [SerializeField] private float dodgeDuration = 0.2f;
    [SerializeField] private float dodgeCooldown = 0.6f;
    [SerializeField] private AfterimageGenerator afterimageGenerator;

    private float nextDodgeTime = 0f;
    private bool isDodging = false;

    public bool IsDodging => isDodging;

    private void Update()
    {
        // Contoh binding dodge menggunakan tombol Left Shift atau Space
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Space))
        {
            AttemptDodge();
        }
    }

    private void AttemptDodge()
    {
        if (isDodging || Time.time < nextDodgeTime) return;

        // Tentukan arah dodge berdasarkan input horizontal terakhir atau posisi X saat ini
        float dodgeDir = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dodgeDir = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dodgeDir = 1f;
        else dodgeDir = (transform.position.x <= 0f) ? 1f : -1f; // Default menghindar ke arah tengah/berlawanan

        StartCoroutine(DodgeRoutine(dodgeDir));
    }

    private IEnumerator DodgeRoutine(float direction)
    {
        isDodging = true;
        nextDodgeTime = Time.time + dodgeCooldown;

        if (afterimageGenerator != null)
        {
            afterimageGenerator.StartAfterimages(dodgeDuration);
        }

        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + new Vector3(direction * dodgeDistance, 0f, 0f);

        // Batasi target agar tidak keluar batas lintasan (asumsi boundary -4 s/d 4)
        targetPos.x = Mathf.Clamp(targetPos.x, -4f, 4f);

        while (elapsed < dodgeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / dodgeDuration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        transform.position = targetPos;
        isDodging = false;
    }
}