using UnityEngine;

public class BoredOtterScript : MonoBehaviour
{

    public Rigidbody2D myRigidBody;
    public float otterJumpForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true)
        {
            Jump();
        }

    }

    public void Jump()
    {
        myRigidBody.linearVelocity = new Vector2(0, 1) * otterJumpForce;
    }
}
