using UnityEngine;
using UnityEngine.InputSystem;

/*
 * Feng Lee
 * 12/3/26
 * Create code for CC_Player
*/

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float jumpForce = 6f;

    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 2.5f;

    private CharacterController cc;
    private Vector2 moveInput;
    private Vector2 moveDirection;
    private bool jumpPressed;
    private float verticalVelocity;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    private void Update()
    {
        GetMoveInput();
        GetJumpInput();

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

        verticalVelocity += gravity * Time.deltaTime;

        if (cc.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -1;
        }

        moveDirection *= moveSpeed;
        moveDirection.y = verticalVelocity;

        cc.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    private void GetJumpInput()
    {
        jumpPressed = false;
        
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpPressed = true;
    }

    private void Jump()
    {
        if (jumpPressed && cc.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
