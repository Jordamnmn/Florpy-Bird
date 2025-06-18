using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;
    public AudioSource metalPipe;
    public AudioSource pointSFX;
    public Bird_Script bird;

    void Start()
    {
        bird = GameObject.FindGameObjectWithTag("Bird").GetComponent<Bird_Script>();
    }

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        if (bird.birdIsAlive)
        {
            pointSFX.Play();
            playerScore += scoreToAdd;
            scoreText.text = playerScore.ToString();
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        if (bird.birdIsAlive)
        {
            metalPipe.Play();
            gameOverScreen.SetActive(true);
        }
    }
}
