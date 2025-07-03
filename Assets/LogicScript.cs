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
    public GameObject highScoreScreen;
    public AudioSource metalPipe;
    public AudioSource pointSFX;
    public Bird_Script bird;
    public HighScoreScript highScore;
    private PlayerControllerScript playerController;

    private MusicScript music;
    private bool paused = false;

    void Awake()
    {
        bird = GameObject.FindGameObjectWithTag("Bird").GetComponent<Bird_Script>();
        music = GameObject.FindGameObjectWithTag("Music").GetComponent<MusicScript>();
        playerController = GameObject.FindGameObjectWithTag("Controller").GetComponent<PlayerControllerScript>();
        highScore = GameObject.FindGameObjectWithTag("Score").GetComponent<HighScoreScript>();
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
            Debug.Log("Died");
            metalPipe.Play();
            music.stopMusic();

            if (playerScore >= highScore.getHighScore())
            {
                Debug.Log("updating High Score");
                playerController.disableAllControls();
                highScoreScreen.SetActive(true);
            }
            else
            {
                Debug.Log("Setting Game Over State");
                setGameOverState();
            }

        }
    }

    public void finishedHighScore(string name)
    {
        Debug.Log(name);
        playerController.enableAllControls();
        highScore.updateHighScore(playerScore, name);
        highScoreScreen.SetActive(false);
        setGameOverState();
    }
    public void setGameOverState()
    {
        gameOverScreen.SetActive(true);
        playerController.setDiedControls();
    }

    public void switchPause()
    {
        if (paused) unPause();
        else pause();
    }

    public void pause()
    {
        Time.timeScale = 0;
        pauseScreen.SetActive(true);
        music.pauseMusic();
        paused = true;
    }

    public void unPause()
    {
        Time.timeScale = 1;
        pauseScreen.SetActive(false);
        music.unpauseMusic();
        paused = false;
    }

}
