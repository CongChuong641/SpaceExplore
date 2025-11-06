using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class LaserBeam : MonoBehaviour
{
    [SerializeField]
    private float speed = 15.0f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.up * speed;
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}