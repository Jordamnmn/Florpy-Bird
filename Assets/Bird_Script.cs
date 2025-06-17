using UnityEngine;
using UnityEngine.InputSystem;

public class Bird_Script : MonoBehaviour
{
    public float flapStrength;
    public Rigidbody2D myRigidBody;
    
    public InputAction jump;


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
        
    }

    // Update is called once per frame
    void Update()
    {
        if (jump.IsPressed())
        {
            myRigidBody.linearVelocityY = flapStrength;
        }
        
    }
}
