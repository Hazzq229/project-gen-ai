using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float maxSpeed = 15f;
    public float acceleration = 8f;
    public float deceleration = 4f;
    public float turnSpeed = 10f;

    public float currentSpeed { get; private set; }

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private Vector2 screenBounds;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        // Menghitung batas layar berdasarkan kamera utama
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
    }

    void Update()
    {
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");

        // Kalkulasi kecepatan vertikal (simulasi maju)
        if (movementInput.y > 0)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        }
        else if (movementInput.y < 0)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, (deceleration * 2) * Time.deltaTime); // Rem lebih kuat
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.deltaTime); // Deselerasi natural
        }
    }

    void FixedUpdate()
    {
        // Pergerakan horizontal
        Vector2 newPosition = rb.position + new Vector2(movementInput.x * turnSpeed * Time.fixedDeltaTime, 0);

        // Batasi posisi horizontal (kiri/kanan)
        float objectWidth = transform.localScale.x / 2;
        newPosition.x = Mathf.Clamp(newPosition.x, -screenBounds.x + objectWidth, screenBounds.x - objectWidth);

        // Pergerakan vertikal semu (pemain hanya bisa bergerak di area sepertiga bawah hingga tengah layar)
        float verticalOffset = movementInput.y * (maxSpeed / 3) * Time.fixedDeltaTime;
        newPosition.y = Mathf.Clamp(rb.position.y + verticalOffset, -screenBounds.y + 1f, 0f);

        rb.MovePosition(newPosition);
    }
}