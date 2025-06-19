using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;
public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;
    public GameObject pauseScreen;
    public AudioSource metalPipe;
    public AudioSource pointSFX;
    public Bird_Script bird;
    public PlayerControl menuControls;

    private bool paused = false;

    void Awake()
    {
        bird = GameObject.FindGameObjectWithTag("Bird").GetComponent<Bird_Script>();
        menuControls = new PlayerControl();
        menuControls.MenuControls.Enable();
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
            menuControls.MenuControls.Disable();
            bird.disableControls();
        }
    }

    public void switchPause()
    {
        if (paused) unPause();
        else pause();
    }

    private void pause()
    {
        Time.timeScale = 0;
        pauseScreen.SetActive(true);
    }

    private void unPause()
    {
        Time.timeScale = 1;
        pauseScreen.SetActive(false);
    }
}
