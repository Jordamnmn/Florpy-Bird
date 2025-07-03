using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerControllerScript : MonoBehaviour
{
    public PlayerControl controls;
    private PlayerInput inputs;
    private Bird_Script bird;
    private LogicScript logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controls = new PlayerControl();
        inputs = GetComponent<PlayerInput>();
        inputs.SwitchCurrentActionMap("Gameplay");
        // controls.Enable();

        bird = GameObject.FindGameObjectWithTag("Bird").GetComponent<Bird_Script>();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    // void Update()
    // {

    // }

    private void OnEnable()
    {
        controls.Enable();
    }
    private void OnDisable()
    {
        controls.Disable();
    }
    private void OnBirdJump()
    {
        Debug.Log("jumping");
        bird.birdJump();
    }

    private void OnPause()
    {
        Debug.Log("pausing");
        inputs.SwitchCurrentActionMap("Pause");
        logic.pause();
    }

    private void OnContinue()
    {
        Debug.Log("continuing");
        inputs.SwitchCurrentActionMap("Gameplay");
        logic.unPause();
    }

    private void OnCloseGame()
    {
        Debug.Log("closing");
        Application.Quit();
    }

    private void OnRetry()
    {
        logic.restartGame();
    }

    public void setDiedControls()
    {
        inputs.SwitchCurrentActionMap("Died");
    }

    public void disableAllControls()
    {
        inputs.actions.Disable();
    }

    public void enableAllControls()
    {
        inputs.actions.Enable();
    }
}

