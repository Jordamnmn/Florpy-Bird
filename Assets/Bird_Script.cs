using UnityEngine;
using UnityEngine.InputSystem;

public class Bird_Script : MonoBehaviour
{
    public float flapStrength;
    public Rigidbody2D myRigidBody;

    public InputAction jump;
    public LogicScript logic;
    public bool birdIsAlive = true;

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
    }

    // Update is called once per frame
    void Update()
    {
        if (jump.IsPressed() && birdIsAlive)
        {
            myRigidBody.linearVelocityY = flapStrength;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}
