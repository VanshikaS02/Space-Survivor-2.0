using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public AudioSource audioSource;
    public AudioClip asteroidHitSound;
    public AudioClip repairPickupSound;

    public int health = 3;
    public int maxHealth = 3;

    public TMP_Text healthText;
    public GameObject gameOverText;
    public GameManager gameManager;

    public float minX = -8.3f;
    public float maxX = 8.3f;
    public float minY = -4.5f;
    public float maxY = 4.5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isGameOver = false;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        if (isGameOver || gameManager.hasWon)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;

        Vector2 clampedPosition = rb.position;

        clampedPosition.x = Mathf.Clamp(
            clampedPosition.x,
            minX,
            maxX
        );

        clampedPosition.y = Mathf.Clamp(
            clampedPosition.y,
            minY,
            maxY
        );

        rb.position = clampedPosition;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver || gameManager.hasWon)
        {
            return;
        }

        if (other.gameObject.name.Contains("Asteroid"))
        {
            health = health - 1;

            FlashPlayer();
            audioSource.PlayOneShot(asteroidHitSound);

            if (health <= 0)
            {
                health = 0;
                isGameOver = true;
                gameManager.hasLost = true;

                gameOverText.SetActive(true);
                gameManager.restartButton.SetActive(true);

                Debug.Log("GAME OVER");
            }

            healthText.text = "HITS BEFORE BOOM: " + health;

            Debug.Log("Player Health: " + health);

            Destroy(other.gameObject);
        }

        if (other.gameObject.name.Contains("RepairPickup"))
        {
            if (health < maxHealth)
            {
                health = health + 1;
                FlashRepair();

                audioSource.PlayOneShot(repairPickupSound);
                healthText.text = "HITS BEFORE BOOM: " + health;
                

                Destroy(other.gameObject);

                Debug.Log(
                    "Repair Pickup Collected! Health: " + health
                );
            }
        }
    }

    void FlashPlayer()
    {
        spriteRenderer.color = Color.red;

        Invoke(nameof(ResetPlayerColor), 0.2f);
    }

    void ResetPlayerColor()
    {
        spriteRenderer.color = Color.white;
    }

    void FlashRepair()
    {
        spriteRenderer.color = Color.green;
        Invoke(nameof(ResetPlayerColor), 0.2f);
    }
}