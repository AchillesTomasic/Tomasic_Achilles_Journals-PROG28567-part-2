using System.Xml.Serialization;
using UnityEngine;

public class Obsticle : MonoBehaviour
{
    private Rigidbody2D rb2D; // rigidbody for the player
    private bool canJump;

    [Header("Vertical")]
    public float apexHeight = 3f; // apex height for the players jump
    public float apexTime = 0.5f; // time that the character will remain in the apex of their jump

    private float gravity; // used for the character gravity
    private float jumpVelocity; // used for the characters jump velocity and how hight they jump
    private float terminalVelocity; // used to stop the character after reaching a terminal speed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2); // sets the gravity on obsticle
        jumpVelocity = 2 * apexHeight / apexTime; // sets the jump velocity on the obsticle
        terminalVelocity = 2 * jumpVelocity; // falling speed caps at half the speed
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        movementUpdate(rb2D.linearVelocity); // sets the movement for the obsticle
    }
    void Update()
    {
        
    }
    // used for the movement of the enemy
    private void movementUpdate(Vector2 velocity)
    {
        velocity.y += gravity * Time.fixedDeltaTime; // used to apply gravity to y velocity
        velocity.y = Mathf.Clamp(velocity.y, -terminalVelocity, velocity.y); // stops the player from falling to fast

        rb2D.linearVelocity = velocity; // sets the rigid bodies velocity equal to the velocity calculated
    }
}
