using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI finalScoreText;

    void Start()
    {
        int score = StaticData.finalScore;

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + score;
        }
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}