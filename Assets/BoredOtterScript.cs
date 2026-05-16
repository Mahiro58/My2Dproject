using UnityEngine;

public class BoredOtterScript : MonoBehaviour
{

    public Rigidbody2D myRigidBody;
    public float otterJumpForce;
    public LogicScript logic;
    public bool otterIsAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        Jump();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && otterIsAlive)
        {
            Jump();
        }

    }

    public void Jump()
    {
        myRigidBody.linearVelocity = new Vector2(0, 1) * otterJumpForce;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        otterIsAlive = false;
    }
}
