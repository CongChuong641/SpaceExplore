using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AsteroidMovement : MonoBehaviour
{
    [SerializeField]
    private float minSpeed = 3.0f; 

    [SerializeField]
    private float maxSpeed = 7.0f; 

    [SerializeField]
    private float maxRotationSpeed = 200.0f; 

    [SerializeField]
    [Range(-0.7f, 0.7f)]
    private float maxHorizontalTilt = 0.5f;

    private Rigidbody2D rb;

    private GameLogic gameLogic; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        float speed = Random.Range(minSpeed, maxSpeed);

        float randomX = Random.Range(-maxHorizontalTilt, maxHorizontalTilt);

        Vector2 randomDirection = new Vector2(randomX, -1.0f).normalized;

        rb.linearVelocity = randomDirection * speed;

        float rotation = Random.Range(-maxRotationSpeed, maxRotationSpeed);

        rb.angularVelocity = rotation;

        gameLogic = FindFirstObjectByType<GameLogic>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Laser"))
        {
            Destroy(other.gameObject);

            if (gameLogic != null)
            {
                gameLogic.AddScore(5);
            }
            Destroy(this.gameObject);
        }
    }

}