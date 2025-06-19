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
    float angleScaleUp;
    [SerializeField]
    float angleScaleDown;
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
        float angle = transform.rotation.eulerAngles.z;
        if (myRigidBody.linearVelocityY > 0)
        {
            angle += angleScaleUp;
            // Debug.Log(angle);
            if (180 > angle && angle > 45)
            {
                angle = 45;
            }
        }
        else if (myRigidBody.linearVelocityY < 0)
        {
            angle -= angleScaleDown;
            // Debug.Log(angle);
            if (180 < angle && angle <= 315)
            {
                angle = 315;
            }
        }
        transform.eulerAngles = new Vector3(0, 0, angle);
    }

    public void disableControls()
    {
        jumpControls.Disable();
    }
    private void OnBirdJump()
    {
        myRigidBody.linearVelocityY = flapStrength;
    }
}
