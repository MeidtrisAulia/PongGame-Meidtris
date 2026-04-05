using UnityEngine;

public class GerakanPlayer : MonoBehaviour
{
    public float kecepatan;
    public float batasAtas;
    public float batasBawah;

    void Update()
    {
        bool ispressingup = Input.GetKey(KeyCode.W);
        bool ispressingdown = Input.GetKey(KeyCode.S);

        if (ispressingup && transform.position.y < batasAtas)
        {
            transform.Translate(Vector2.up * Time.deltaTime * kecepatan);
        }

        if (ispressingdown && transform.position.y > batasBawah)
        {
            transform.Translate(Vector2.down * Time.deltaTime * kecepatan);
        }

        transform.position = new Vector2(
            transform.position.x,
            Mathf.Clamp(transform.position.y, batasBawah, batasAtas)
        );
    }
}