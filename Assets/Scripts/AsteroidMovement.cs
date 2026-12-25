using UnityEngine;

public class AsteroidMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float destroyY = -6f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.down * moveSpeed;
    }

    void Update()
    {
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}