using UnityEngine;
using UnityEngine.InputSystem;

public class Bird_Script : MonoBehaviour
{
    public float flapStrength;
    public Rigidbody2D myRigidBody;

    public InputAction jump;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public Camera cam;

    private void OnEnable()
    {
        jump.Enable();
    }

    private void Onsable()
    {
        jump.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (jump.IsPressed() && birdIsAlive)
        {
            myRigidBody.linearVelocityY = flapStrength;
        }
        Vector3 birdPosition = cam.WorldToScreenPoint(transform.position);
        if (birdPosition.y > Screen.height || birdPosition.y < 0)
        {
            killBird();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        killBird();
    }

    private void killBird()
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}
