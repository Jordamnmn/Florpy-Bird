using UnityEngine;

public class CloudSpawnerScript : MonoBehaviour
{

    public float speedOffset = 0;
    public float heightOffset = 0;
    public float initialSpeed = 0;
    public float scaleOffset = 0;
    private float timer = 0;
    public float spawnrate = 2;
    public GameObject cloudObject;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // cloudObject = GameObject.FindGameObjectWithTag("Cloud");
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnrate)
        {
            spawnCloud();
            timer = 0;
        }
    }

    private void spawnCloud()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        GameObject cloud = Instantiate(cloudObject, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
        float moveSpeed = initialSpeed + Random.Range(-speedOffset, speedOffset);
        float scale = Random.Range(-scaleOffset, scaleOffset);
        cloud.GetComponent<CloudScript>().setup(moveSpeed, scale);
        
    }
}
