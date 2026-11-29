using UnityEngine;
using TMPro;

public class SpeedometerUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Referensi ke script PlayerController sebagai sumber data kecepatan.")]
    [SerializeField] private PlayerController playerController;

    [Tooltip("Komponen TextMeshProUGUI untuk menampilkan angka kecepatan.")]
    [SerializeField] private TextMeshProUGUI speedText;

    [Header("Display Settings")]
    [Tooltip("Satuan kecepatan yang ditampilkan di layar.")]
    [SerializeField] private string speedUnit = "KM/H";

    private void Update()
    {
        if (playerController == null || speedText == null)
        {
            return;
        }

        float speed = playerController.CurrentSpeed;
        int displaySpeed = Mathf.RoundToInt(speed);
        speedText.text = $"{displaySpeed}";
    }
}