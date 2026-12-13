using JetBrains.Annotations;
using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.RenderGraphModule;
public enum CharacterState 
{
    idle,walking,jumping,falling,dead
}

public class PlayerController : MonoBehaviour
{
    
    public enum FacingDirection
    {
        left, right
    }
    public CharacterState currentstate { get; private set;}
    public Action OnStateChange;
    private Rigidbody2D rb2D; // rigidbody for the player
    // movement affected controls //
    [Header("Horizontal")]
    private float acclerationX; //rate of acceleration for the player
    public float timeToReachMaxSpeedX; // time to reach the max speed for the player
    public float maxSpeedX; // max Speed for the player
    public Vector2 velocity; // used to determine the left and right velocity of the player 
    private float deacclerationX; //rate of acceleration for the player
    public float timeToReachDeAccSpeedX; // time to reach the max speed for the player
    public float lastDirection; // gets the previous direction for the player

    // collision boxcast 2d //
    public Collider2D playerCollider; // obtains the players box collider value
    public float BoxcastDistance; // distance the boxcast travels
    public LayerMask[] groundMask; // used to only check the ground layers

    // jumping mechanics //
    [Header("Vertical")]
    public float apexHeight = 3f; // apex height for the players jump
    public float apexTime = 0.5f; // time that the character will remain in the apex of their jump

    private float gravity; // used for the character gravity
    private float jumpVelocity; // used for the characters jump velocity and how hight they jump
    private float terminalVelocity; // used to stop the character after reaching a terminal speed
    public bool isJumping; // checks if player is jumping

    // coyote timer
    public float coyoteTime; // sets the time of the ground where the player can still jump
    private float coyoteTimerCount; // actual timer used to detect if jump is still avalible

    // slope detection 
    [Header("Slopes")]
    public float maxSlopeAngle;// max slope the player can walk up
    private Vector2 groundNormalDir = Vector2.up; // sets the normal direction of the player to up so that it can be compared to the angle of the ground to get the angle
    private bool onSlope; // checks if the player is standing on a slope

    public float heavierGravtity; // places heavier gravity on the player when they release the jump key
    private bool releasedJump;// checks if the player releases the jump key

    void Start()
    {
        
        acclerationX = maxSpeedX/ timeToReachMaxSpeedX; // calculatuion to get the acceleration
        deacclerationX = maxSpeedX / timeToReachDeAccSpeedX; // calculation to get deacceleration
        rb2D = GetComponent<Rigidbody2D>(); // used to set the rigidbody2d to the value set on this instance
        rb2D.gravityScale = 0; // sets the gravity equal to 0
        playerCollider = rb2D.GetComponent<Collider2D>();

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2); // Sets gravity
        jumpVelocity = 2 * apexHeight / apexTime; // sets the jump velocity
        terminalVelocity = 2 * jumpVelocity;
        ChangeState(CharacterState.idle);
        
    }
    private void UpdateCharacterState()
    {
        // if the player has not jumped and is grounded
        if(!isJumping && IsGrounded())
        {
            if (velocity.x != 0) ChangeState(CharacterState.walking); // swaps state to the walking state
        }
    }
    private void Update()
    {
        if (Keyboard.current.wKey.wasReleasedThisFrame)
        {
            releasedJump = true; // player releases the jump key
        }
    }
    void FixedUpdate()
    {
        CoyoteTimer(); // coyote timer counter
        if (currentstate == CharacterState.dead) return; // early exit
        Vector2 playerInput = new Vector2();

        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.
        // used to determine input 

        // if player moves left // 
        if (Keyboard.current.aKey.isPressed)
        {
            playerInput.x = -1; // sets the player input equal to -1
        }
        //if player moves right
        if (Keyboard.current.dKey.isPressed)
        {
            playerInput.x = 1; // sers the player input value equal to 1
        }
        
        MovementUpdate(playerInput);
        jumpInputControl(); // controls jump inputs
        UpdateCharacterState();
    }
    public void jumpInputControl()
    {
        // input to detect if the player presses the w or space key
        if (Keyboard.current.wKey.isPressed && IsGrounded() == true)
        {
            isJumping = true;// sets the jump avalibility to true
            releasedJump = false; // sets the released jump to false so that heavy gravity is not applied
        }
        // used to check if the player is off the ground but wants to jump
        else if (Keyboard.current.wKey.isPressed && IsGrounded() == false && coyoteTimerCount < coyoteTime)
        {
            isJumping = true;// sets the jump avalibility to true
            releasedJump = false; // sets the released jump to false so that heavy gravity is not applied
            coyoteTimerCount += coyoteTime; // adds time equal to the condition so that the player can not consecutivly jump
        }
    
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        // raises the acceleration if the players controller moves
        if (Mathf.Abs(playerInput.x) > 0)
        {
            lastDirection = playerInput.x; // sets the direction that the player is traveling equal to the current input
            velocity.x += acclerationX * Time.fixedDeltaTime; // determines the velocituy of the player over fixed deltatime
        }
        // slows player velocity if player is not moving or the controller is below an epsilon value
        if (Mathf.Abs(playerInput.x) <= 0)
        {
            velocity.x -= deacclerationX * Time.fixedDeltaTime;
        }
        // caps the speed for the player
        if (velocity.x > maxSpeedX)
        {
            velocity.x = maxSpeedX; //sets velocity equal to the max speed x
        }
        // stops the speed from going below zero
        if (velocity.x < 0)
        {
            velocity.x = 0f; // ensures the speed will stop
            if(IsGrounded()) ChangeState(CharacterState.idle); // sets the idle animation when your movement is 0
        }
        float directionalSpeed = velocity.x * lastDirection; // changes the x linear velocity for he rigidbody on the player
        rb2D.linearVelocityX = directionalSpeed;

        //checks if the player is grounded
        if (IsGrounded() && !isJumping)
        {
            velocity.y = 0f; // stops the player from falling into the ground
            if (onSlope)
            {
                Vector2 slopetangent = new Vector2(groundNormalDir.y, -groundNormalDir.x).normalized; // points the upwards arrow 90 degrees so that it is equal with the ground
                rb2D.linearVelocity = slopetangent * directionalSpeed; //set the linear velocity equal to the current direction angle of the ground normalized * the direction
            }
            else // changes the velocity for the character along the y axis
            {
                rb2D.linearVelocityY = velocity.y;
            }
            
        }
        else
        {
            if (releasedJump && velocity.y > 0) velocity.y += gravity * heavierGravtity * Time.fixedDeltaTime;// applies heavier gravity if the jump key is released
            else velocity.y += gravity * Time.fixedDeltaTime; // used to apply gravity to y velocity
            velocity.y = Mathf.Clamp(velocity.y, -terminalVelocity, velocity.y); // stops the player from falling to fast
            if (velocity.y > 0) ChangeState(CharacterState.jumping); // swaps to the upwards jump animation
            else if (velocity.y < 0) ChangeState(CharacterState.falling); //swaps to the downwards animation
            rb2D.linearVelocityY = velocity.y; // changes the velocity for the character along the y axis
        }
        if (isJumping)// checks if the player can register a jump
        {
            velocity.y = jumpVelocity; //sets the jumpvelocity for the player so that they travel upwards
            isJumping = false; //stops the player from jumpoing again until they touch the ground

        }


    }
   
    public bool IsWalking()
    {
        // is the velocity of the player above 
        if(Mathf.Abs(rb2D.linearVelocityX) > 0)
        {
            return true; // sets movement to true
        }
        return false; // sets the movement to false
    }
    public bool IsGrounded()
    {
        // boxcast for the player to detect if they are touching the ground
        for (int i = 0; i < groundMask.Length; i++)
        {
            RaycastHit2D collisionCheck = Physics2D.BoxCast(
                playerCollider.bounds.center,
                new Vector2(playerCollider.bounds.size.x, BoxcastDistance),
                0f, // always points downward
                Vector2.down,
                playerCollider.bounds.extents.y + BoxcastDistance,
                groundMask[i]);

            // checks if there is ground in the boxcast check
            if (collisionCheck)
            {
                groundNormalDir = collisionCheck.normal;// sets the normal direction of the player point upwards equal to the angle of the ground
                float slopeAngleDotProduct = Vector2.Dot(groundNormalDir, Vector2.up); // takes current angle of the ground and the direction upwards and gets the dot product
                float slopeAngle = Mathf.Acos(Mathf.Clamp(slopeAngleDotProduct, -1f, 1f)) * Mathf.Rad2Deg;// coverts the dot product to degrees (refrence for that calculation used here)
                                                                                                          //player is on a slope but its not steep //
                if (slopeAngle > 1f && slopeAngle < maxSlopeAngle)
                {
                    onSlope = true;//player is on slope
                    return true; // player is on ground
                }

                // player is not on a slope and is on the ground //
                onSlope = false; // the player is not on a slope or on the ground
                return true; // player is on ground
            }
        }
            groundNormalDir = Vector2.up; // the players normal direction is always up 
            onSlope = false; // the player is not on a slope or on the ground
            return false;// if the player is vertically moving
        
    }

    public FacingDirection GetFacingDirection()
    {
        if(lastDirection == 1)
        {
            return FacingDirection.right;
        }
        return FacingDirection.left;
    }
    private void ChangeState(CharacterState state)
    {
        if (currentstate == state) return;
        currentstate = state;
        OnStateChange?.Invoke(); // ? asks if somethings here, if not null do this else just skip. if not null ivoke, skip otherwise
    }
    private void CoyoteTimer()
    {
        // if the player is not grounded, start the coyote timer
        if (IsGrounded() == false)
        {
            coyoteTimerCount += Time.deltaTime;// starts ticking time on the coyoteTimerCount
        }
        // checks if the players grounded
        if (IsGrounded() == true)
        {
            coyoteTimerCount = 0;  //resets the coyote timer when the player touches the ground
        }
    }
    }
