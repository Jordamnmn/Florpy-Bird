using UnityEngine;

public class CloudScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed = 0;
    
    public float deadZone = -50;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void setup(float moveSpeed, float scale)
    {
        this.moveSpeed = moveSpeed;
        transform.localScale += new Vector3(scale, scale, scale);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
        if (transform.position.x < deadZone)
        {
            Debug.Log("Cloud Deleted");
            Destroy(gameObject);
        }
    }
}
