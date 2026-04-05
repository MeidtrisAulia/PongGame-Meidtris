using UnityEngine;

public class PongAI : MonoBehaviour
{
    public float speed = 5f;
    public GameObject ball;

    void Update()
    {
        if (ball == null) return;

        if (ball.transform.position.y > transform.position.y)
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        else
            transform.Translate(Vector2.down * speed * Time.deltaTime);
    }
}