using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreCounter : MonoBehaviour
{
    public TextMeshProUGUI scoreboardText;
    public GameObject ball;

    public int playerScore = 0;
    public int aiScore = 0;
    public int winningScore = 11;

    public float xBoundary = 10f;

    void Start()
    {
        UpdateScore();
    }

    void Update()
    {
        if (ball.transform.position.x <= -xBoundary)
        {
            aiScore++;
            HandleScore();
        }
        else if (ball.transform.position.x >= xBoundary)
        {
            playerScore++;
            HandleScore();
        }
    }

    void HandleScore()
    {
        UpdateScore();
        ResetBall();

        if (playerScore >= winningScore)
        {
            SceneManager.LoadSceneAsync(1);
        }
        else if (aiScore >= winningScore)
        {
            SceneManager.LoadSceneAsync(2);
        }
    }

    void ResetBall()
    {
        ball.transform.position = Vector3.zero;

        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Invoke("LaunchAgain", 1f);
    }

    void LaunchAgain()
    {
        GerakanBola gb = ball.GetComponent<GerakanBola>();
        if (gb != null)
        {
            gb.LaunchBall();
        }
    }

    void UpdateScore()
    {
        scoreboardText.text = playerScore + " - " + aiScore;
    }
}