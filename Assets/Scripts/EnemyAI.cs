using System.Collections.Generic;  
using UnityEngine;

// Base enemy AI script that handles enemies patrol movement between set points in a ping-pong pattern.

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public List<Vector3> patrolPoints = new List<Vector3>(); // Assign in inspector, placed point in scene will be the first patrol point.
    public float moveSpeed = 2f;
    public float distanceToPoint = 0.1f; // Distance to consider point as 'reached'.
    public float waitTime = 2f; // Time to wait at each point.

    private float waitTimer = 0f;
    private bool isWaiting = false;
    private int currentPointIndex = 0;
    private int direction = 1; // 1 = forward, -1 = backward

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        if (patrolPoints.Count == 0)
        {
            Debug.Log("No patrol points assigned to EnemyAI.");
            enabled = false;
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Handles waiting logic and point switching.
    void Update()
    {
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                MoveToNextPoint();
            }
        }
    }

    // Applies physics based movement when moving in FixedUpdate.
    void FixedUpdate()
    {
        if (!isWaiting)
        {
            Patrol();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // Move the enemy towards the current patrol point and flips sprite based on direction.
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
}