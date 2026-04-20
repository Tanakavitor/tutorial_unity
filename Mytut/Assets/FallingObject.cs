using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public float fallSpeed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Make it fall downward
        rb.linearVelocity = new Vector2(0, -fallSpeed);
        
    }
    void Update()
    {
        Debug.Log("Position: " + transform.position);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If it hits the player
        if (other.CompareTag("Player"))
        {
            // Kill the player
            GameController.Die();
            
            // Destroy the falling object
            Destroy(gameObject);
        }
    }
}