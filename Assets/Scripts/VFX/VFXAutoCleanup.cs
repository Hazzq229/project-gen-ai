using UnityEngine;

public class VFXAutoCleanup : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.6f;

    private void OnEnable()
    {
        CancelInvoke(nameof(Cleanup));
        Invoke(nameof(Cleanup), lifetime);
    }

    private void Cleanup()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}