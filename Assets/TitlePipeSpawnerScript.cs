using UnityEngine;

public class TitlePipeSpawnerScript : MonoBehaviour
{
    [SerializeField]
    float speedOffset;
    [SerializeField]
    float heightOffset;
    [SerializeField]
    float initialSpeed;
    [SerializeField]
    float scaleOffset;
    private float timer;
    [SerializeField]
    float spawnrate;
    [SerializeField]
    float upperRotation;
    [SerializeField]
    float lowerRotation;
    public GameObject bgPipe;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnrate)
        {
            spawnPipe();
            timer = 0;
        }
    }

    private void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        GameObject pipe = Instantiate(bgPipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
        
        float moveSpeed = initialSpeed + Random.Range(-speedOffset, speedOffset);
        float scale = Random.Range(-scaleOffset, scaleOffset);
        float rotationSpeed = Random.Range(lowerRotation, upperRotation) * (Random.Range(0,1) * 2 - 1);
        pipe.GetComponent<BGPipeScript>().setup(moveSpeed, scale, rotationSpeed);
        
    }
}
