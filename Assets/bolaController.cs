using UnityEngine;

public class GerakanBola : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startingSpeed = 5f;
    public float maxSpeed = 15f;
    public float speedIncrement = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        LaunchBall();
    }

  
    public void LaunchBall()
    {
        float xDirection = Random.Range(0, 2) == 0 ? -1 : 1;
        float yDirection = Random.Range(-0.5f, 0.5f);

        Vector2 direction = new Vector2(xDirection, yDirection).normalized;
        rb.linearVelocity = direction * startingSpeed;
    }

    void Update()
    {
        // Cegah bola terlalu horizontal (biar ga lurus terus)
        if (Mathf.Abs(rb.linearVelocity.y) < 1f)
        {
            Vector2 v = rb.linearVelocity;
            v.y = Random.Range(0, 2) == 0 ? -2f : 2f;
            rb.linearVelocity = v;
        }

        // Batasi kecepatan
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            Vector2 v = rb.linearVelocity;
            v.x = Mathf.Sign(v.x) * (Mathf.Abs(v.x) + speedIncrement);
            rb.linearVelocity = v;
        }
    }
}
