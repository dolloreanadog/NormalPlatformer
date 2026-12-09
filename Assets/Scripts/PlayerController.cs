using UnityEngine;
using Player.Platformer;

public class PlayerController : MonoBehaviour, IPlatformerPlayerController
{
    private Rigidbody2D rb;
    [Tooltip("Horizontal acceleration applied to the player when moving left or right.")]
    public float acceleration = 50f; // This is super high, so change it
    [Tooltip("Horizontal deceleration applied to the player when no input is given.")]
    public float deceleration = 20f;
    [Tooltip("Maximum horizontal speed the player can reach.")]
    public float maxSpeed = 5f;

    [Tooltip("Initial jump force applied when the jump button is pressed.")]
    public float jumpForce = 10f;
    public float wallJumpForce = 10f;
    // We're doing it the Mario way, where holding jump gives a higher jump
    [Tooltip("Multiplier for gravity when the jump button is held down, allowing for higher jumps.")]
    [Range(1f, 1.2f)]
    public float jumpGravityMultiplier = 2f;
    [Tooltip("Base gravity applied to the player.")]
    public float gravity = 20f;
    // State variables
    bool isGrounded = false;
    private bool isTouchingWall = false;


    // Jump management
    private int availableJumps = 2;
    // Get which direction the wall is in, so we can jump away from it
    private float wallDirection = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        PlayerInput(Time.deltaTime);
    }

    // Handles player input for movement and jumping
    public void PlayerInput(float deltaTime)
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector2 velocity = rb.linearVelocity;

        velocity.x = HorizontalMovement(horizontalInput, velocity, deltaTime);

        velocity = Jump(velocity, deltaTime);

        ApplyGravity(velocity, deltaTime);

    }

    public float HorizontalMovement(float horizontalInput, Vector2 velocity, float deltaTime)
    {
        if (horizontalInput != 0)
        {
            // Apply acceleration to the player's horizontal velocity based on input
            velocity.x += horizontalInput * acceleration * deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
            
        }
        else
        {
            // Apply deceleration to slow the player down when no input is given
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * deltaTime);
        }
        return velocity.x;
    }

    public Vector2 Jump(Vector2 velocity, float deltaTime)
    {
        if (Input.GetButtonDown("Jump") && availableJumps > 0 && !isTouchingWall)
        {
            velocity.y = jumpForce;
            availableJumps--;
        }
        else if (Input.GetButtonDown("Jump") && isTouchingWall)
        {
            velocity.y = jumpForce;
            availableJumps--;
            // Bounce the player away from the wall in the opposite direction
            velocity.x = wallDirection * -wallJumpForce;

        }

        if (Input.GetButton("Jump") && velocity.y > 0)
        {
            velocity.y += jumpGravityMultiplier * gravity * deltaTime;
        }

        return velocity;
    }

    public void ApplyGravity(Vector2 velocity, float deltaTime)
    {
        velocity.y -= gravity * deltaTime;
        rb.linearVelocity = velocity;
    }

    private void CheckGround(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            availableJumps = 2; // Reset jumps when grounded
        } else {
            isGrounded = false;
        }
    }

    private void CheckWall(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = true;
            // Determine the direction of the wall relative to the player
            wallDirection = Mathf.Sign(collision.transform.position.x - transform.position.x);
            Debug.Log("Wall direction: " + wallDirection);
        } else {
            isTouchingWall = false;
            wallDirection = 0f; // Reset wall direction when not touching
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);

        CheckWall(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        CheckGround(collision);

        CheckWall(collision);
    }
}
