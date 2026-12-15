using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{

    public enum FacingDirection
    {
        left, right
    }

    [Header("References")]
    public Rigidbody2D body2D;

    [Header("Horizontal")]
    public float maxSpeed = 5f;
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;
    public bool canDash = true;
    public float dashAmount = 10f;

    [Header("Vertical")]
    public float apexHeight = 3f;
    public float apexTime = 0.5f;
    public bool doubleJumpCheck = true;

    [Header("Ground Checking")]
    public Vector2 groundCheckOffset = new (0f, -0.65f);
    public Vector2 groundCheckSize = new(0.5f, 0.1f);
    public LayerMask groundCheckMask;

    [Header("Wall Checking")]
    public Vector2 leftWallCheckOffset = new (-0.5f, 0f);
    public Vector2 leftWallCheckSize = new(0.1f, 0.5f);
    public LayerMask leftWallCheckMask;
    public Vector2 rightWallCheckOffset = new(0.5f, 0f);
    public Vector2 rightWallCheckSize = new(0.1f, 0.5f);
    public LayerMask rightWallCheckMask;

    public float wallSmashForce = 10f;
    public bool isSmacking = false;

    private float acceleration;
    private float deceleration;

    private float gravity;
    private float jumpVelocity;
    private float terminalVelocity;

    private Vector2 velocity;

    private bool isTouchingLeftWall = false;
    private bool isTouchingRightWall = false;
    private bool isGrounded = false;
    private bool isJumping = false;

    private FacingDirection facingDirection = FacingDirection.right;

    private Keyboard keyboard;
    private Mouse mouse;

    private float duration = 0.5f;
    private float dashTimer = 0f;

    void Start()
    {
        body2D.gravityScale = 0;

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
        terminalVelocity = gravity;

        keyboard = Keyboard.current;
        mouse = Mouse.current;
    }

    void Update()
    {

        if (keyboard.shiftKey.isPressed && canDash)//for dash
        {
            dash();
            canDash = false;
        }

        if (canDash == false)
        {
            dashTimer += Time.deltaTime;
            if (dashTimer >= duration)
            {
                dashTimer = 0;
                canDash = true;
            }
        }

        CheckForGround();
        CheckForLeftWall();
        CheckForRightWall();

        Vector2 playerInput = new ();

        if (mouse.leftButton.isPressed)
        {
            isSmacking = true;

            if (isTouchingLeftWall == true && facingDirection == FacingDirection.left)
            {
                wallSmack(wallSmashForce);
            }
            else if (isTouchingRightWall == true && facingDirection == FacingDirection.right)
            {
                wallSmack(-wallSmashForce);
            }
        }

        if (keyboard.aKey.isPressed)
        {
            playerInput.x += -1;
            facingDirection = FacingDirection.left;
        }

        if (keyboard.dKey.isPressed)
        {
            playerInput.x += 1;
            facingDirection = FacingDirection.right;
        }

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            doubleJumpCheck = true;
            isJumping = true;
        }

        if (isGrounded == false)
        {
            if (keyboard.spaceKey.wasPressedThisFrame && doubleJumpCheck == true)
            {
                doubleJump();
            }
        }

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        if (playerInput.x != 0)
        {
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
        }
    }


    private void FixedUpdate()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
        }
        else
        {
            velocity.y = 0;
        }

        if (isJumping)
        {
            velocity.y = jumpVelocity;
            isJumping = false;
        }
        
        body2D.linearVelocity = velocity;
    }

    private void wallSmack(float direction)
    {
        velocity.x = maxSpeed * dashAmount * direction;
        velocity.y = jumpVelocity/2;
    }

    private void doubleJump()
    {
        if (IsGrounded() == false && doubleJumpCheck == true)
        {
            isJumping = true;
            doubleJumpCheck = false;
        }
    }

    private void dash()
    {
        if(canDash == true)
        {
            if (facingDirection == FacingDirection.right)
            {
                velocity.x = maxSpeed * dashAmount;
            }
            else if (facingDirection == FacingDirection.left)
            {
                velocity.x = -maxSpeed * dashAmount;
            }
        }
    }

    private void CheckForGround()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position + (Vector3)groundCheckOffset,
            groundCheckSize,
            0,
            groundCheckMask);
    }

    private void CheckForLeftWall()
    {
        isTouchingLeftWall = Physics2D.OverlapBox(
            transform.position + (Vector3)leftWallCheckOffset,
            leftWallCheckSize,
            0,
            leftWallCheckMask);
    }

    private void CheckForRightWall()
    {
        isTouchingRightWall = Physics2D.OverlapBox(
            transform.position + (Vector3)rightWallCheckOffset,
            rightWallCheckSize,
            0,
            rightWallCheckMask);
    }


    public bool IsWalking()
    {
        return velocity.x != 0;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public bool IsTouchingLeftWall()
    {
        return isTouchingLeftWall;
    }

    public bool IsTouchingRightWall()
    {
        return isTouchingRightWall;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)groundCheckOffset, groundCheckSize);
        Gizmos.DrawWireCube(transform.position + (Vector3)leftWallCheckOffset, leftWallCheckSize);
        Gizmos.DrawWireCube(transform.position + (Vector3)rightWallCheckOffset, rightWallCheckSize);
    }
}
