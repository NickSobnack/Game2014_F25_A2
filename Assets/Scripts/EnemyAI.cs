using System.Collections.Generic;
using UnityEngine;

// Base enemy AI script that handles enemies patrol movement between set points in a ping-pong pattern.
public class EnemyAI : MonoBehaviour, ICombatant
{
    [Header("Patrol Settings")]
    public List<Vector3> patrolPoints = new List<Vector3>(); // Assign in inspector.
    public float moveSpeed = 2f;
    public float distanceToPoint = 0.1f; // Distance to consider point as 'reached'.
    public float waitTime = 2f; // Time to wait at each point.
    public float maxChaseDistance = 8f; // Max distance away from patrol point before returning to patrol mode.
    
    [SerializeField] float currentHealth = 10;
    [SerializeField] float maxHealth = 10;

    private float waitTimer = 0f;
    private int currentPointIndex = 0;
    private int direction = 1; // 1 = forward, -1 = backward
    private bool isWaiting = false;
    private bool isChasing = false;

    PlayerMovement player;
    private Vector3 closestPatrolPoint;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D bodyCollider;
    private Collider2D detectionCollider;

    private bool isPlayerSeen = false;
    private bool LOS = false;
    [SerializeField] LayerMask layerMask;

    void Start()
    {
        if (patrolPoints.Count == 0)
        {
            Debug.Log("No patrol points assigned to EnemyAI.");
            enabled = false;
            return;
        }

        detectionCollider = transform.GetChild(0).GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = FindObjectOfType<PlayerMovement>();
    }

    // Moves to and wait at patrol points. If chasing and gets too far from patrol point, stops and return to patrol mode.
    // Checks for line of sight to player when in detection range but cannot see through obstacles or from behind.
    void Update()
    {
        if (isWaiting && !isChasing)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                MoveToNextPoint();
            }
        }

        if (isChasing && player != null)
        {
            float distanceFromPatrol = Vector3.Distance(transform.position, closestPatrolPoint);
            if (distanceFromPatrol > maxChaseDistance)
            {
                isChasing = false;
                player = null;
                isWaiting = false;
            }
        }

        if (isPlayerSeen && player != null)
        {
            RaycastHit2D hit = Physics2D.Linecast(transform.position, player.transform.position, layerMask);

            Vector2 playerDirection = player.transform.position - transform.position;
            bool isLookingAtPlayer = (playerDirection.x > 0 && spriteRenderer.flipX)
                      || (playerDirection.x < 0 && !spriteRenderer.flipX);

            LOS = hit.collider != null && hit.collider.CompareTag("Player") && isLookingAtPlayer;

            if (LOS)
            {
                isChasing = true;
                closestPatrolPoint = GetClosestPatrolPoint();
            }
        }
    }

    // If chasing, move towards player else if patrolling, move towards current patrol point.
    void FixedUpdate()
    {
        if (isChasing && player != null && LOS)
        {
            ChasePlayer();
        }
        else if (!isWaiting)
        {
            Patrol();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // Moves the enemy towards the current patrol point.
    void Patrol()
    {
        Vector3 targetPoint = patrolPoints[currentPointIndex];
        Vector3 directionVector = targetPoint - transform.position;
        Vector2 moveDir = directionVector.normalized;
        rb.linearVelocity = moveDir * moveSpeed;

        if (rb.linearVelocity.x < -0.01f)
            spriteRenderer.flipX = false;
        else if (rb.linearVelocity.x > 0.01f)
            spriteRenderer.flipX = true;

        if (Vector3.Distance(transform.position, targetPoint) < distanceToPoint)
        {
            rb.linearVelocity = Vector2.zero;
            isWaiting = true;
            waitTimer = waitTime;
        }
    }

    // Ping pongs between patrol points.
    void MoveToNextPoint()
    {
        currentPointIndex += direction;

        if (currentPointIndex >= patrolPoints.Count)
        {
            currentPointIndex = patrolPoints.Count - 2;
            direction = -1;
        }
        else if (currentPointIndex < 0)
        {
            currentPointIndex = 1;
            direction = 1;
        }
    }

    // Chases the player if within detection range.
    void ChasePlayer()
    {
        Vector3 directionVector = player.transform.position - transform.position;
        Vector2 moveDir = directionVector.normalized;
        rb.linearVelocity = moveDir * moveSpeed;

        FlipSprite(rb.linearVelocity.x);
    }

    // Finds the closest patrol point to the enemy's current position.
    Vector3 GetClosestPatrolPoint()
    {
        Vector3 closest = patrolPoints[0];
        float minDistance = Vector3.Distance(transform.position, closest);

        foreach (var point in patrolPoints)
        {
            float distance = Vector3.Distance(transform.position, point);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = point;
            }
        }
        return closest;
    }

    // Helper method that flips the sprite based on the direction it's facing.
    void FlipSprite(float xVelocity)
    {
        if (xVelocity < -0.01f)
            spriteRenderer.flipX = false;
        else if (xVelocity > 0.01f)
            spriteRenderer.flipX = true;
    } 
    
    // If player enters detection range, start chasing and records closest patrol point.
    // Uses child collider as trigger for detection.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           Attack(other.gameObject.GetComponent<ICombatant>());
        }
    }

    public void HandleDetectionColliderEnter(Collider2D other)
    {
        player = other.GetComponent<PlayerMovement>();
        if (player != null)
        {
            isPlayerSeen = true;
            closestPatrolPoint = GetClosestPatrolPoint();
        }
    }

    public void Attack(ICombatant other)
    {
        other.Hurt(3);
    }
    
    public void Hurt(float damage = 10)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
            Death();
    }
    
    public void Death()
    {
        Destroy(this.gameObject, 0.5f);
        
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public float GetMaxHealth()
    {
        return maxHealth;
    }
    
    // When player exits detection range, stop chasing.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
            LOS = false;
            isChasing = false;
        }
    }

    private void OnDrawGizmos()
    {
        Color drawColor = (LOS) ? Color.green : Color.red;

        if (isPlayerSeen && player != null)
        {
            Debug.DrawLine(transform.position, player.transform.position, drawColor);
        }
    }
    
    
}
