using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float maxSpeed;
    [SerializeField] private Transform groundPoint;
    [SerializeField] private LayerMask groundMask;
    private InputAction moveAction;
    
    private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    bool joystickActive = false;
    public bool isGrounded;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = inputActions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        
    }
    
    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundPoint.position, 0.1f, groundMask);
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
        Jump();
    }

    private void Move()
    {
        float moveValue = moveAction.ReadValue<Vector2>().x;
        
        rb.AddForce(Vector2.right * moveValue * speed);
        rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocity.x, -maxSpeed, maxSpeed), rb.linearVelocity.y);
        
        if (moveValue > 0.01f || moveValue < -0.01f)
            spriteRenderer.flipX = moveValue < -0.01f;
    }

    private void Jump()
    {
        bool jumping = moveAction.ReadValue<Vector2>().y > 0;
        
        if (isGrounded && jumping)
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    public Vector3 GetFootPosition()
    {
        return groundPoint.position + Vector3.up * 0.2f;
    }

}
