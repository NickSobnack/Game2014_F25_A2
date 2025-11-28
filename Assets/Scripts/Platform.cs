using Unity.VisualScripting;
using UnityEngine;

public class Platform : MonoBehaviour
{
    public enum MoveType { Horizontal, Vertical }

    [SerializeField] MoveType movementType;
    [SerializeField] float speed = 5;
    [SerializeField] float distance = 5;

    Vector2 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.PingPong(Time.time * speed, distance);

        if (movementType == MoveType.Horizontal)
            transform.position = new Vector2(startPosition.x + movement, transform.position.y);
        else
            transform.position = new Vector2(transform.position.x, startPosition.y + movement);
    }
}
