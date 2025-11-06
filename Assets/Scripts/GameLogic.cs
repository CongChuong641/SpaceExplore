using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameLogic : MonoBehaviour
{
    [Header("Kết nối UI")]
    [SerializeField]
    private TextMeshProUGUI scoreText;

    [Header("Kết nối Đối tượng")]
    [SerializeField]
    private GameObject player;

    [Header("Hình ảnh Phá hủy")]
    [SerializeField]
    private Sprite destroyedSprite; 

    private int score = 0; 
    private bool isGameOver = false;

    void Start()
    {
        score = 0;
        isGameOver = false;
        UpdateScoreText(); 
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
    public void AddScore(int points)
    {
        if (isGameOver)
        {
            return;
        }

        score += points;
        UpdateScoreText(); 
        StaticData.finalScore = score;
    }

    public void GameOver()
    {
        if (isGameOver) return; 

        isGameOver = true;
        Debug.Log("GAME OVER!"); 

        if (player != null)
        {
            player.GetComponent<PlayerController>().enabled = false;

            player.GetComponent<Collider2D>().enabled = false;

            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            if (destroyedSprite != null)
            {
                player.GetComponent<SpriteRenderer>().sprite = destroyedSprite;
            }
            
            StartCoroutine(LoadEndGameScene());
        }
    }

    private IEnumerator LoadEndGameScene()
    {
        yield return new WaitForSeconds(1.0f);

        SceneManager.LoadScene("EndGame");
    }
}