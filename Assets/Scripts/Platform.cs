using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class Platform : MonoBehaviour
{
    public enum MoveType { Horizontal, Vertical, DiagonalRight, DiagonalLeft, Custom }

    [Header("Platform Movement")]
    [SerializeField] MoveType movementType;
    [SerializeField] float speed = 5;
    [SerializeField] float distance = 5;

    [SerializeField] float customMovementSpeedFactor = 0.01f;
    [SerializeField] List<Transform> pathPoints = new List<Transform>();

    List<Vector3> destinationPoints = new List<Vector3>();
    Vector2 startPosition;
    Vector2 endPosition;
    float timer = 0;
    int destinationIndex = 0;

    void Start()
    {
        startPosition = transform.position;

        foreach (Transform t in pathPoints)
        {
            destinationPoints.Add(t.position);
        }
        destinationPoints.Add(transform.position);

        endPosition = destinationPoints[destinationIndex];
    }

    void Update()
    {
        Move();
    }

    void FixedUpdate()
    {
        if (movementType == MoveType.Custom)
        {
            if (timer < 1)
                timer += customMovementSpeedFactor;
            else
            {
                timer = 0;
                destinationIndex++;

                if (destinationIndex >= destinationPoints.Count)
                    destinationIndex = 0;

                startPosition = endPosition;
                endPosition = destinationPoints[destinationIndex];
            }
        }
    }

    void Move()
    {
        float movement = Mathf.PingPong(Time.time * speed, distance);

        switch (movementType)
        {
            case MoveType.Horizontal:
                transform.position = new Vector2(startPosition.x + movement, transform.position.y);
                break;

            case MoveType.Vertical:
                transform.position = new Vector2(transform.position.x, startPosition.y + movement);
                break;

            case MoveType.DiagonalRight:
                transform.position = new Vector2(startPosition.x + movement, startPosition.y + movement);
                break;

            case MoveType.DiagonalLeft:
                transform.position = new Vector2(startPosition.x - movement, startPosition.y + movement);
                break;

            case MoveType.Custom:
                transform.position = Vector2.Lerp(startPosition, endPosition, timer);
                break;
        }
    }
}
