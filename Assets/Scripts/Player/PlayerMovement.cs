using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PinePie.SimpleJoystick;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Transform groundPoint;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] JoystickController screenJoystick;
    [SerializeField] private float speed, maxSpeed, jumpForce;

    private InputAction moveAction;
    private Rigidbody2D rb;
    private Animator animator;

    public bool isGrounded;
    public bool isJumping = false;
    
    void Start()
    {
        moveAction = inputActions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();    

    }
    
    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundPoint.position, 0.1f, groundMask);
        AnimationStateController();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
        Jump();
    }

    void AnimationStateController()
    {
        // Run, Idle
        if (isGrounded)
        {
            if (rb.linearVelocityX > 0.1f || rb.linearVelocityX < -0.1f)
            {
                animator.SetInteger("State", 1);
            }
            else
            {
                animator.SetInteger("State", 0);
            }

            isJumping = false;
        }
        else
        {
            // Jump, Fall
            if (rb.linearVelocity.y >= 0f)
            {
                if (!isJumping)
                { 
                    isJumping = true;
                    animator.SetInteger("State", 2);
                }
            }
            else
            {
                animator.SetInteger("State", 3);
            }
        }
    }

    void Move()
    {
        float xAxisValue = screenJoystick.InputDirection.x + moveAction.ReadValue<Vector2>().x;
        if (xAxisValue != 0)
        {
            rb.AddForce(Vector2.right * xAxisValue * speed);
            rb.linearVelocityX = Mathf.Clamp(rb.linearVelocityX, -maxSpeed, maxSpeed);

            CheckDirection(xAxisValue);
        }
    }

    void Jump()
    {
        float yAxisValue = screenJoystick.InputDirection.y + moveAction.ReadValue<Vector2>().y;

        if (isGrounded && yAxisValue > .7f) // Higher than deadzone set under joystick settings.
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void CheckDirection(float xValue)
    {
        if (xValue > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (xValue < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    public Vector3 GetFootPosition()
    {
        return groundPoint.position + Vector3.up * 0.2f;
    }
}
