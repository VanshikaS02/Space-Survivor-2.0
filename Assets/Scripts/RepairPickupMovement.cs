using UnityEngine;

public class RepairPickupMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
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