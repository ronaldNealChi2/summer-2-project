using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Ensure you have TextMeshPro package installed

public class PlayerController : MonoBehaviour 
{
    public float forwardSpeed = 5f;
    private Rigidbody rb;
    public float jumpForce = 5f;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    public float speed = 0;
    private float movementX;
    private float movementY;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public GameObject gameOverMenu;

    // Add new variables under public LayerMask groundLayer
    private AudioSource audioSource;

    public float laneOffset = 4f; // Distance between lanes
    private int currentLane = 1; // 0 = left, 1 = center, 2 = right
    private int numLanes = 3;
    public float laneChangeSpeed = 10f;
    private float startZ; // Starting Z position for score calculation
    public float score = 0f;
    public TMP_Text scoreText;
    private float speedBoostTimer = 0f;
    private float originalSpeed;
    private float originalJump;
    private float jumpBoostTimer = 0f;
    // add variables for jump powerup

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpeedPowerup"))
        {
            // Simple speed boost: +5 for 5 seconds
            originalSpeed = forwardSpeed;
            forwardSpeed += 5f;
            speedBoostTimer = 5f;
            Destroy(other.gameObject);
        }
        if (other.CompareTag("JumpPowerup"))
        {
            // remember the original jumpForce value
            originalJump = jumpForce;
            // increase the jump force
            jumpForce += 5f;
            // set a jump powerup timer
            jumpBoostTimer += 5f;
            // destroy other object
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("KillBlock"))
        {
            Destroy(this.gameObject);
        }

    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startZ = transform.position.z;
        audioSource = GetComponent<AudioSource>();
        gameOverMenu.SetActive(false);
    }

    void Update()
    {

      // Keyboard input for lane change (can be replaced with touch/swipe)
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            ChangeLane(-1);
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            ChangeLane(1);

        // Smoothly move to target lane position
        Vector3 pos = transform.position;
        float targetX = (currentLane - 1) * laneOffset;
        pos.x = Mathf.Lerp(pos.x, targetX, laneChangeSpeed * Time.deltaTime);
        transform.position = pos;
        score = transform.position.z - startZ;
        if (scoreText != null)
            scoreText.text = ((int)score).ToString("D6");
        // Display score as 6 digits with leading zeroes
        if (speedBoostTimer > 0f)
        {
        speedBoostTimer -= Time.deltaTime;
            if (speedBoostTimer <= 0f)
            {
                forwardSpeed = originalSpeed;
            }
        }
        if (jumpBoostTimer > 0f)
        {
        jumpBoostTimer -= Time.deltaTime;
            if (jumpBoostTimer <= 0f)
            {
                jumpForce = originalJump;
            }
        }



    }
    void FixedUpdate()
    {
        float yVelocity = rb.linearVelocity.y; // preserve gravity
        float xVelocity = 0f;
        float zVelocity = forwardSpeed; // always move forward

        rb.linearVelocity = new Vector3(xVelocity, yVelocity, zVelocity);
    }

     void ChangeLane(int direction)
    {
        currentLane = Mathf.Clamp(currentLane + direction, 0, numLanes - 1);
    }
    void OnJump()
    {
        if (IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            audioSource.PlayOneShot(audioSource.clip);
        }
    }
    
bool IsGrounded()
{
    Collider col = GetComponent<Collider>();
    float rayLength = 0.1f; // Small fudge factor
    Vector3 origin = new Vector3(transform.position.x, col.bounds.min.y + 0.01f, transform.position.z);

    // Raycast straight down from just below the collider's lowest point
    bool grounded = Physics.Raycast(origin, Vector3.down, rayLength, groundLayer, QueryTriggerInteraction.Ignore);

    Debug.DrawRay(origin, Vector3.down * rayLength, grounded ? Color.green : Color.red, 0.1f);
    Debug.Log($"IsGrounded: {grounded} at position {origin}");
    return grounded;
}
}


/*Here’s a broad overview (prompt list) for making a 2.5D endless runner in Unity:

Describe the core gameplay loop and player goals.
Prompt for setting up a new Unity project and choosing the right template.

Ask how to design and create the player character and its movement.

Prompt for implementing automatic forward movement and lane/axis controls.

Ask how to set up the camera for a 2.5D perspective.

Prompt for creating and spawning ground/platform segments endlessly.

Ask how to design and spawn obstacles and pickups.
Prompt for handling collisions, scoring, and player failure states.
Ask how to add visual polish: materials, lighting, effects, and UI.
Prompt for adding sound effects and background music.
Ask how to optimize performance for endless generation.
Prompt for building and testing the game on target platforms.
Following these prompts, you can generate detailed steps for each part and build a complete 2.5D endless runner game.*/