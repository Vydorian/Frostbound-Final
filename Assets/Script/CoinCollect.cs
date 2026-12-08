using UnityEngine;
using TMPro;

public class CoinCollect : MonoBehaviour
{
    public TMP_Text scoreText;
    private static int score = 0;

    [RuntimeInitializeOnLoadMethod]
    private static void ResetScore()
    {
        score = 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            score += 100;
            scoreText.text = "Score: " + score;
            Destroy(gameObject);
        }
    }
}