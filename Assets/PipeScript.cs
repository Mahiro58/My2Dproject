using UnityEngine;

public class PipeScript : MonoBehaviour
{
    public float pipeSpeed = 5f;
    public float destroyXPosition = -20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * pipeSpeed * Time.deltaTime;

        if (transform.position.x < destroyXPosition)
        {
            Debug.Log("Pipe Deleted.");
            Destroy(gameObject);
        }
    }
}
