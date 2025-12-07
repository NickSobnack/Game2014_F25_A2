using System;
using System.Collections.Generic;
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
    [SerializeField] private float walkableInclineDegrees = 50f;

    private InputAction moveAction;
    private Rigidbody2D rb;
    private Animator animator;
    private int state;
    Vector2 forwardCheck = (Vector2.down + Vector2.right).normalized;
    Vector2 backwardCheck = (Vector2.down + Vector2.left).normalized;
    private float  walkableCosine;

    public bool isGrounded;
    public bool isJumping = false;
    private float stickX;
    private float stickY;
    private float incline;
    private bool isDead = false;
    
    void Start()
    {
        walkableCosine = Mathf.Cos(Mathf.Deg2Rad * walkableInclineDegrees);
        state = Animator.StringToHash("State");
        moveAction = inputActions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    
    private void Update()
    {
        AnimationStateController();
    }
    
    void FixedUpdate()
    {
        PollInput();
        HandleGroundCollision();
        Move();
        Jump();
    }

    void AnimationStateController()
    {
        animator.speed = 1;
        // Run, Idle
        if (isGrounded)
        {
            if (rb.linearVelocityX > 0.1f || rb.linearVelocityX < -0.1f)
            {
                animator.SetInteger(state, 1);
                animator.speed = rb.linearVelocity.magnitude / speed * 2;
            }
            else
            {
                animator.SetInteger(state, 0);
            }

            isJumping = false;
        }
        // Jump, Fall
        else
        {
            if (!isJumping && rb.linearVelocity.y > 0f)
            {
                isJumping = true;
                animator.SetInteger(state, 2); 
            }
            else if (rb.linearVelocity.y < 0f)
            {
                animator.SetInteger(state, 3);
            }
        }
        
        animator.speed = Mathf.Clamp(animator.speed, 0.7f, 1.5f);
    }

    void Move()
    {
        if (stickX != 0)
        {
            rb.AddForce(Vector2.right * stickX * speed);
            
            if (incline > walkableCosine && incline < 0.98f)
            {
                Debug.Log("Incline: " + incline);
                float yInclineBoost = Mathf.Pow(incline - walkableCosine, 2) * speed * 10;
                rb.AddForce(Vector2.up * yInclineBoost);
            }
            
            if (rb.linearVelocity.magnitude > maxSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

            CheckDirection(stickX);
        }
    }

    void Jump()
    {
        if (isGrounded && stickY > .7f && rb.linearVelocityY <= 0) // Higher than deadzone set under joystick settings.
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void PollInput()
    {
        if (!isDead)
        {
            stickY = screenJoystick.InputDirection.x + moveAction.ReadValue<Vector2>().y;
            stickX = screenJoystick.InputDirection.x + moveAction.ReadValue<Vector2>().x;
        }
        else
        {
            stickY = 0;
            stickX = 0;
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

    void OnDrawGizmos()
    {
        Gizmos.color =  isGrounded ? Color.green : Color.red;
        
        if (stickX > 0)
            Gizmos.DrawWireSphere(groundPoint.position + new Vector3(forwardCheck.x, forwardCheck.y, 0) * 0.3f, 0.2f);
        else if (stickX < 0)
            Gizmos.DrawWireSphere(groundPoint.position + new Vector3(backwardCheck.x, backwardCheck.y, 0) * 0.3f, 0.2f);
        else 
            Gizmos.DrawWireSphere(groundPoint.position + Vector3.down * 0.3f, 0.2f);
    }

    private void HandleGroundCollision()
    {
        Vector2 pos = new Vector2(groundPoint.position.x, groundPoint.position.y);
        RaycastHit2D hit;
    
        if (stickX > 0)
        {
            hit = Physics2D.CircleCast(pos, 0.2f, forwardCheck, 0.3f, groundMask);
        }
        else if (stickX < 0)
        {
            hit = Physics2D.CircleCast(pos, 0.2f, backwardCheck, 0.3f, groundMask);
        }
        else
        {
            hit = Physics2D.CircleCast(pos, 0.2f, Vector2.down, 0.3f, groundMask);
        }

        if (hit.collider != null)
        {
            incline = Mathf.Abs(Vector2.Dot(hit.normal, Vector2.up));
        }
        else 
        {
            incline = 0;
        }
        
        hit = Physics2D.CircleCast(pos, 0.3f, Vector2.down, 0.2f, groundMask);
        
        if (hit.collider != null)
            isGrounded = true;
        else 
            isGrounded = false;
    }

    public void PlayerDeath()
    {
        isDead = true;
        animator.SetTrigger("Death");
    }

}
