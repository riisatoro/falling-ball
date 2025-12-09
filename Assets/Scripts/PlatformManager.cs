using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    public float movementSpeed = 0.5f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void FixedUpdate()
    {
        rb.MovePosition(rb.position + Vector2.up * movementSpeed * Time.deltaTime);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            Destroy(gameObject);
        }
    }

    public void Update()
    {
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }
}
