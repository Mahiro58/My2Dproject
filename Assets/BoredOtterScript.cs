using UnityEngine;

public class BoredOtterScript : MonoBehaviour
{

    public Rigidbody2D myRigidBody;
    public float otterJumpForce;
    public LogicScript logic;
    public bool otterIsAlive = true;
    public AudioClip jumpSound;
    public AudioClip gameOverSound;
    private AudioSource audioSource;
    public float topLimit = 8.5f;
    public float bottomLimit = -8.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        audioSource = GetComponent<AudioSource>();
        Jump();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && otterIsAlive)
        {
            Jump();
        }

        if (otterIsAlive && transform.position.y > topLimit || transform.position.y < bottomLimit)
        {
            logic.GameOver();
            otterIsAlive = false;
            audioSource.PlayOneShot(gameOverSound);
        }

    }

    public void Jump()
    {
        myRigidBody.linearVelocity = new Vector2(0, 1) * otterJumpForce;
        audioSource.PlayOneShot(jumpSound);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        otterIsAlive = false;
        audioSource.PlayOneShot(gameOverSound);
    }
}
