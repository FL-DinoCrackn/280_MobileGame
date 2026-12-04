using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Feng Lee
 * 12/3/26
 * Create code for Mobile Game project and move my main character
*/

// It seems I've run to an issue where I wanted to stop my Main Character to jump infinitely since it's was a bug. I followed
// a previous lecture notes that handle the issue and I took a lot of trial and error into it but it still would jump infinitely.

public class RigidbodyPlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 moveDirection;
    private bool jumpPressed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        GetMoveInput();
        GetJumpInput();
    }

    private void FixedUpdate()
    {
        Move();
        Jump();
    }

    private void GetMoveInput()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            moveInput.y += 1;
        if (Keyboard.current.sKey.isPressed)
            moveInput.y -= 1;
        if (Keyboard.current.aKey.isPressed)
            moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed)
            moveInput.x += 1;

        moveInput = moveInput.normalized;

    }

    private void Move()
    {
        moveDirection = new Vector2(moveInput.x, moveInput.y);

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveDirection.x * moveSpeed;
        //velocity.y = moveDirection.y * moveSpeed;

        rb.linearVelocity = velocity;

    }

    private void GetJumpInput()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpPressed = true;
    }

    private void Jump()
    {
        if (jumpPressed && IsGrounded())
        {
            Vector2 velocity = rb.linearVelocity;
            velocity.y = jumpForce;
            rb.linearVelocity = velocity;
        }

        jumpPressed = false;
    }

    private bool IsGrounded()
    {
        bool grounded = false;

        if (Physics2D.Raycast(transform.position, Vector2.down, 1.1f))
        grounded = true;

        return grounded;
    }
}
