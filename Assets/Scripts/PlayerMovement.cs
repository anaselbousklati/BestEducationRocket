using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private GameManager gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager != null && !gameManager.gameIsRunning) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        if (gameManager != null && !gameManager.gameIsRunning) return;
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Asteroid"))
        {

             if (gameManager != null)
        {
            gameManager.GameOver();
        }
        else
        {
            Debug.Log("Geen GameManager gevonden!");
        }
        }

        if (other.CompareTag("Collectible"))
        {
            if (gameManager != null)
            {
                gameManager.AddScore(1);
            }

            Destroy(other.gameObject);
        }
    }
}
