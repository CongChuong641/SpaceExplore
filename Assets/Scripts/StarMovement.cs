using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class StarMovement : MonoBehaviour
{
    [SerializeField]
    private float speed = 4.0f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.down * speed;
    }
}