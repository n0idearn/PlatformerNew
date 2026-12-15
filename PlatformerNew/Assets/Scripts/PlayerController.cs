using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public Rigidbody2D rb;
    public float maxSpeed = 8f;
    public float accelerationTime = 0.2f;
    public float decelerationTime = 0.1f;
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    public float terminalSpeed = 15f;
    public float coyoteTime = 0.15f;
    private float gravity;
    private float initialJumpVelocity;
    private float timeSinceGrounded;
    public float dashSpeed = 20f;
    public float dashDuration = 0.1f;
    public float dashCooldown = 1f;
    public float wallJumpSpeed = 8f;
    public float crateKnockSpeed = 15f;
    public float crateKnockDuration = 0.2f;

    public float walkingThreshold = 0.01f;
    private FacingDirection facingDirection = FacingDirection.right;

    private List<Collider2D> groundColliders = new List<Collider2D>();
    private List<Collider2D> wallColliders = new List<Collider2D>();

    private bool wasGrounded;
    private bool hasJumped;
    private float dashTimer;
    private float dashCooldownTimer;
    private float dashDirection;
    private float wallJumpDirection;
    private bool hasWallJumped;
    private bool wasJumpHeld;
    private float crateKnockTimer;

    void Start()
    {
        rb.gravityScale = 0f;
    }

    void FixedUpdate()
    {

        Vector2 playerInput = new Vector2();

        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput += Vector2.left;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput += Vector2.right;
        }

        if (Keyboard.current.spaceKey.isPressed)
        {
            playerInput += Vector2.up;
        }

        bool dashInput = Keyboard.current.leftShiftKey.isPressed;

        MovementUpdate(playerInput, dashInput);

        bool grounded = IsGrounded();
        if (grounded != wasGrounded)
        {
            //Debug.Log("IsGrounded changed to: " + grounded);
            wasGrounded = grounded;
        }
    }

    private void MovementUpdate(Vector2 movementInput, bool dashInput)
    {
        float velocityX = rb.linearVelocity.x;

        if (movementInput.x != 0f)
        {
            float acceleration = maxSpeed / accelerationTime;
            velocityX += movementInput.x * acceleration * Time.fixedDeltaTime;

            if (velocityX > maxSpeed)
            {
                velocityX = maxSpeed;
            }
            else if (velocityX < -maxSpeed)
            {
                velocityX = -maxSpeed;
            }

            if (movementInput.x < 0f)
            {
                facingDirection = FacingDirection.left;
            }
            else
            {
                facingDirection = FacingDirection.right;
            }
        }
        else
        {
            float deceleration = maxSpeed / decelerationTime;
            if (velocityX > 0f)
            {
                velocityX -= deceleration * Time.fixedDeltaTime;
                if (velocityX < 0f)
                {
                    velocityX = 0f;
                }
            }
            else if (velocityX < 0f)
            {
                velocityX += deceleration * Time.fixedDeltaTime;
                if (velocityX > 0f)
                {
                    velocityX = 0f;
                }
            }
        }

        if (dashTimer > 0)
        {
            dashTimer -= Time.fixedDeltaTime;
        }
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.fixedDeltaTime;
        }

        if (dashInput && dashCooldownTimer <= 0f)
        {
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            if (facingDirection == FacingDirection.right)
            {
                dashDirection = 1f;
            }
            else
            {
                dashDirection = -1f;
            }
        }

        if (dashTimer > 0f)
        {
            velocityX = dashDirection * dashSpeed;
        }

        gravity = -2f * apexHeight / (apexTime * apexTime);
        initialJumpVelocity = 2f * apexHeight / apexTime;

        float velocityY = rb.linearVelocity.y;

        if (IsGrounded() && velocityY <= 0f)
        {
            timeSinceGrounded = 0f;
            hasJumped = false;
        }
        else
        {
            timeSinceGrounded += Time.fixedDeltaTime;
        }

        bool jumpJustPressed = movementInput.y > 0f && !wasJumpHeld;
        wasJumpHeld = movementInput.y > 0f;

        if (!hasJumped && timeSinceGrounded <= coyoteTime && movementInput.y > 0f)
        {
            velocityY = initialJumpVelocity;
            hasJumped = true;
        }
        else if (!IsGrounded() && IsTouchingWall() && jumpJustPressed)
        {
            velocityY = initialJumpVelocity;
            velocityX = wallJumpDirection * wallJumpSpeed;
        }
        else if (IsGrounded() && velocityY <= 0f)
        {
            velocityY = 0f;
        }
        else
        {
            velocityY += gravity * Time.fixedDeltaTime;
        }

        if (crateKnockTimer > 0f)
        {
            crateKnockTimer -= Time.fixedDeltaTime;
            velocityY = -crateKnockSpeed;
        }

        //Debug.Log("Vertical speed: " + velocityY);
        rb.linearVelocity = new Vector2(velocityX, velocityY);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
        CheckWall(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
        CheckWall(collision);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        groundColliders.Remove(collision.collider);
        wallColliders.Remove(collision.collider);
    }

    private void CheckGround(Collision2D collision)
    {
        bool touchingGround = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                touchingGround = true;
            }
        }

        if (touchingGround)
        {
            if (!groundColliders.Contains(collision.collider))
            {
                groundColliders.Add(collision.collider);
            }
        }
        else
        {
            groundColliders.Remove(collision.collider);
        }
    }

    public bool IsWalking()
    {
        return rb.linearVelocity.x > walkingThreshold || rb.linearVelocity.x < -walkingThreshold;
    }
    public bool IsGrounded()
    {
        return groundColliders.Count > 0;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    private void CheckWall(Collision2D collision)
    {
        bool touchingWall = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.x > 0.5f)
            {
                touchingWall = true;
                wallJumpDirection = 1f;
            }
            else if (contact.normal.x < -0.5f)
            {
                touchingWall = true;
                wallJumpDirection = -1f;
            }
        }

        if (touchingWall)
        {
            if (!wallColliders.Contains(collision.collider))
            {
                wallColliders.Add(collision.collider);
            }
        }
        else
        {
            wallColliders.Remove(collision.collider);
        }
    }

    public bool IsTouchingWall()
    {
        return wallColliders.Count > 0;
    }

    public void ApplyCrateKnock()
    {
        crateKnockTimer = crateKnockDuration;
    }
}
