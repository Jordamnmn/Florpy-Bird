using UnityEngine;
using UnityEngine.InputSystem;

public class Bird_Script : MonoBehaviour
{
    public float flapStrength;
    public Rigidbody2D myRigidBody;

    public PlayerControl jumpControls;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public Camera cam;



    [SerializeField]
    float rotationDecceleration;

    [SerializeField]
    float jumpAcceleration;
    private float currentRotation = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        jumpControls = new PlayerControl();
        jumpControls.Enable();
        // jumpControls.GameControls.Enable();
        // jumpControls.MenuControls.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        if (birdIsAlive) calculateAngle();

        Vector3 birdPosition = cam.WorldToScreenPoint(transform.position);
        if (birdPosition.y > Screen.height || birdPosition.y < 0)
        {
            killBird();
            if (birdPosition.y < 0)
            {
                Destroy(gameObject);
            }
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

    private void calculateAngle()
    {

        currentRotation -= rotationDecceleration*Time.deltaTime;

        float angle = transform.rotation.eulerAngles.z + currentRotation;

        if (180 > angle && angle > 45)
        {
            angle = 45;
            // currentRotation = 0;
        }
        else if (180 < angle && angle <= 315) angle = 315;
        Debug.Log(currentRotation);
        transform.eulerAngles = new Vector3(0, 0, angle);
    }

    public void disableControls()
    {
        jumpControls.Disable();
    }
    private void OnBirdJump()
    {
        myRigidBody.linearVelocityY = flapStrength;
        currentRotation = jumpAcceleration;
    }
}
