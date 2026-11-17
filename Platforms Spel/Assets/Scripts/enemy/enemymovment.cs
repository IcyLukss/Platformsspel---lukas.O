using UnityEngine;

public class enemymovment : MonoBehaviour
{

    [SerializeField] float moveSpeed = 1f;

    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("End Point"))
        {
            FlipHorizontalMovement();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        FlipHorizontalMovement();
    }


    void FlipHorizontalMovement()
    {
        moveSpeed = -moveSpeed;
        transform.localScale = new Vector2 (-transform.localScale.x, transform.localScale.y);
    }
}
