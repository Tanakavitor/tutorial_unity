using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    AudioSource audio;
    public float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audio = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Collect items
        if (other.CompareTag("Coletavel"))
        {
            audio.Play();
            GameController.Collect();
            Destroy(other.gameObject);
        }
        
        // NEW: Get hit by falling enemy
        if (other.CompareTag("Inimigo"))
        {
            GameController.Die();
            Destroy(other.gameObject);
        }
    }
}