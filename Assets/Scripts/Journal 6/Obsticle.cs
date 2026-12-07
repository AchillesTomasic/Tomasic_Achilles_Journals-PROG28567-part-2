using System.Xml.Serialization;
using UnityEngine;

public class Obsticle : MonoBehaviour
{
    // general collision and rigidbody infromation
    [Header("Collision Detection")]
    private Rigidbody2D rb2D; // rigidbody for the player
    public Vector2 boxcastDistance; // distance for the boxcast bellow the enemy
    private Collider2D enemyCollider; // collider for the enemy
    public LayerMask groundLayer; // mask layer for the ground

    [Header("Vertical")]
    public float apexHeight = 3f; // apex height for the players jump
    public float apexTime = 0.5f; // time that the character will remain in the apex of their jump

    private float gravity; // used for the character gravity
    private float jumpVelocity; // used for the characters jump velocity and how hight they jump
    private float terminalVelocity; // used to stop the character after reaching a terminal speed
    private bool canJump; // allows the enemy to jump
    public bool isGround; // used to check if the player is grounded
    [Header("Horizontal")]
    private float speed; // movementSpeed of the player
    public float direction;// direction for the enemy
    public float HorizontalSpeed; // speed the enemy moves horizontally
[Header("JumpTimer")]
    private float jumpTimer; // timer between jumps
    public float timeBetweenJumps; // the time it takes to jump again once landed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>(); // sets the rigid body
        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2); // sets the gravity on obsticle
        jumpVelocity = 2 * apexHeight / apexTime; // sets the jump velocity on the obsticle
        terminalVelocity = 2 * jumpVelocity; // falling speed caps at half the speed
        enemyCollider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        isGround = isGrounded(boxcastDistance.y, enemyCollider, groundLayer); // book for checking if grounded
        MovementUpdate(rb2D.linearVelocity,isGround); // sets the movement for the obsticle
        SelectDirection(); // used to move the enemy horizontally
    }
    void Update()
    {
        if (isGround) jumpTimer += Time.deltaTime; // raise the timer when the enemy is on the ground
        else jumpTimer = 0;// resets the timer

        if (jumpTimer > timeBetweenJumps) canJump = true;
    }
    // used for the movement of the enemy
    private void MovementUpdate(Vector2 velocity, bool isGrounded)
    {
        // if the enemy is not of the ground apply gravity
        if (!isGrounded)
        {
            velocity.x = speed * Time.fixedDeltaTime;
            velocity.y += gravity * Time.fixedDeltaTime; // used to apply gravity to y velocity
            velocity.y = Mathf.Clamp(velocity.y, -terminalVelocity, velocity.y); // stops the player from falling to fast
        }

        else
        {
            velocity.x = 0;
            velocity.y = 0;
        }

        if (canJump) // if the enemy can jump
        {
            velocity.y = jumpVelocity; //sets the jumpvelocity for the enemy so that they travel upwards
            canJump = false; //stops the player from jumpoing again until they touch the ground
        }
            rb2D.linearVelocity = velocity; // sets the rigid bodies velocity equal to the velocity calculated
    }
    private void SelectDirection()
    {
        if (!isGround) speed = HorizontalSpeed * direction;
        if(isGround) speed = 0;
        if (HitWall(boxcastDistance.x, enemyCollider, groundLayer) && !isGround)
        {
            direction *= -1; // swaps the direction
        }

    }
    private bool HitWall(float BoxcastDistanceX, Collider2D enemyCollider, LayerMask groundMask) 
    {
        // raycast checks if enemy is on the ground
        RaycastHit2D collisionCheck = Physics2D.BoxCast(
           enemyCollider.bounds.center,
           new Vector2(enemyCollider.bounds.size.x + BoxcastDistanceX, enemyCollider.bounds.size.y / 2),
           0f, // always points downward
           new Vector2(Mathf.Sign(direction), 0), // points in the curret direction of the enemy
           enemyCollider.bounds.extents.y / 2,
           groundMask);
        if (collisionCheck) return true; // if enemy hits wall
        else return false; // if enemy doesn's hit a wall
    }

    private bool isGrounded(float BoxcastDistance, Collider2D enemyCollider,LayerMask groundMask)
    {
        // raycast checks if enemy is on the ground
        RaycastHit2D collisionCheck = Physics2D.BoxCast(
           enemyCollider.bounds.center,
           new Vector2(enemyCollider.bounds.size.x, BoxcastDistance),
           0f, // always points downward
           Vector2.down,
           enemyCollider.bounds.extents.y + BoxcastDistance,
           groundMask);

        if(collisionCheck) return true;// if on ground
        return false; // if not on ground
    }
}
