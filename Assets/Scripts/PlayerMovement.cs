using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using PinePie.SimpleJoystick;

public class PlayerMovement : MonoBehaviour, ICombatant
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Transform groundPoint;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] JoystickController screenJoystick;
    [SerializeField] private float speed, maxSpeed, jumpForce;
    [SerializeField] private float walkableInclineDegrees = 50f;

    private InputAction moveAction;
    private InputAction attackAction;
    private Rigidbody2D rb;
    private Animator animator;
    private int stateHash;
    private int deadHash;
    private int attackHash;
    private int hurtHash;
    Vector2 forwardCheck = (Vector2.down + Vector2.right).normalized;
    Vector2 backwardCheck = (Vector2.down + Vector2.left).normalized;
    private float  walkableCosine;
    
    [SerializeField] private float maxHealth = 50f;
    private float currentHealth;
    
    public bool isGrounded;
    public bool isJumping = false;
    private float stickX;
    private float stickY;
    private float incline;
    private bool isDead = false;
    private bool isAttacking = false;
    private bool isHurt = false;
    private bool attackPolled = false;

    void Awake()
    {
        currentHealth = maxHealth;
    }
    
    void Start()
    {
        
        walkableCosine = Mathf.Cos(Mathf.Deg2Rad * walkableInclineDegrees);
        stateHash = Animator.StringToHash("State");
        deadHash = Animator.StringToHash("Dead");
        hurtHash = Animator.StringToHash("Hurt");
        attackHash = Animator.StringToHash("Attack");
        moveAction = inputActions.FindAction("Move");
        attackAction = inputActions.FindAction("Attack");
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    
    private void Update()
    {
        if (!isDead && !isAttacking && !isHurt)
        {
            if (attackPolled || attackAction.triggered) Attack();
        }

        attackPolled = false;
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
        if (isAttacking)
            animator.speed = 0.5f;
        else if (isGrounded)
        {
            if (rb.linearVelocityX > 0.1f || rb.linearVelocityX < -0.1f)
            {
                animator.SetInteger(stateHash, 1);
                animator.speed = rb.linearVelocity.magnitude / speed * 2;
            }
            else
            {
                animator.SetInteger(stateHash, 0);
            }

            isJumping = false;
        }
        // Jump, Fall
        else
        {
            if (!isJumping && rb.linearVelocity.y > 0f)
            {
                isJumping = true;
                animator.SetInteger(stateHash, 2); 
            }
            else if (rb.linearVelocity.y < 0f)
            {
                animator.SetInteger(stateHash, 3);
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
            SoundManager.instance.PlaySoundFX(1);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void PollInput()
    {
        if (!isDead && !isAttacking && !isHurt)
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
        Vector3 dir = spriteRenderer.flipX ? Vector3.left : Vector3.right;
        if (isAttacking)
            Gizmos.DrawWireSphere(transform.position + dir * 0.8f, 1f);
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

    public void Death()
    {
        GameManager.Instance.DecrementLives();
        isDead = true;
        animator.SetBool(deadHash, true);
        StartCoroutine(DeathAnimation());
    }

    IEnumerator DeathAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        DeathPlane.instance.RespawnPlayer();
        isDead = false;
        animator.SetBool(deadHash, false);
        if (GameManager.Instance.GetCurrentLives() > 0)
        {
            currentHealth = maxHealth;
        }
        else
        {
            GameManager.Instance.GameOver();
        }
    }

    public void Attack()
    {
        isAttacking = true;
        animator.SetBool(attackHash, true);
        StartCoroutine(AttackAnimationDelay());
    }

    IEnumerator AttackAnimationDelay()
    {
        SoundManager.instance.PlaySoundFX(2);
        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
        animator.SetBool(attackHash, false);
        AttackDamage();
    }

    void AttackDamage()
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.useTriggers = true;
        filter.layerMask = enemyMask;
        
        RaycastHit2D[] hit = new RaycastHit2D[3];
        Vector2 dir = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Physics2D.CircleCast(transform.position, 1f, dir, filter, hit, 0.8f);
        for (int i = 0; i < hit.Length; i++)
        {
            if (hit[0].collider != null)
            {
                ICombatant combatant = hit[0].collider.transform.GetComponent<ICombatant>();
                if (combatant != null)
                {
                    combatant.Hurt(10);
                    SoundManager.instance.PlaySoundFX(3);
                    return;
                }
            }
        }
    }

    public void PollAttack()
    {
        attackPolled = true;
    }
    
    public void Hurt(float damage)
    {
        isHurt = true;
        animator.SetBool(hurtHash, true);
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            isHurt = false;
            Death();
            return;
        }
        StartCoroutine(HurtAnimationDelay());
    }
    
    IEnumerator HurtAnimationDelay()
    {
        yield return new WaitForSeconds(0.5f);
        isHurt = false;
        animator.SetBool(hurtHash, false);
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
    
    
    
}
