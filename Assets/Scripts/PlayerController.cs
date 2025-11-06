using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] 
public class PlayerController : MonoBehaviour
{
    private GameLogic gameLogic; 

    [SerializeField]
    private float moveSpeed = 8.0f; 

    private Rigidbody2D rb;      
    private Vector2 moveInput;   

    [Header("Shooting Settings")] 
    [SerializeField]
    private GameObject laserPrefab; 

    [SerializeField]
    private Transform firePoint;

    [SerializeField]
    private float fireRate = 0.25f; 

    private float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        gameLogic = FindFirstObjectByType<GameLogic>();
    }

    void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize();

        if (Input.GetButton("Fire1") && Time.time > nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void FixedUpdate()
    {
        // Vận tốc = hướng di chuyển (đã chuẩn hóa) * tốc độ
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void Shoot()
    {
        Instantiate(laserPrefab, firePoint.position, firePoint.rotation);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            Destroy(collision.gameObject);

            if (gameLogic != null)
            {
                gameLogic.GameOver();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Star"))
        {
            Destroy(other.gameObject);

            if (gameLogic != null)
            {
                gameLogic.AddScore(10);
            }
        }
    }
}