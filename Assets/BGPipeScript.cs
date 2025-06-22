using UnityEngine;

public class BGPipeScript : MonoBehaviour
{
    public float moveSpeed = 0;
    
    public float deadZone = -50;
    public float rotationSpeed = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void setup(float moveSpeed, float scale, float rotationSpeed)
    {
        this.moveSpeed = moveSpeed;
        this.rotationSpeed = rotationSpeed;
        transform.localScale += new Vector3(scale, scale, scale);
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < deadZone)
        {
            Debug.Log("BGPipe Deleted");
            Destroy(gameObject);
        }
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
