using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WaterBehaviour : MonoBehaviour
{
    [Header("Water Movement")]
    [SerializeField] private float moveDistance = 5f;   
    [SerializeField] private float moveSpeed = 1f;      
    [SerializeField] private float waitTime = 4f;       

    [Header("Platform to disable")]
    [SerializeField] private TilemapCollider2D tilemapCollider;
    [SerializeField] private CompositeCollider2D compositeCollider;

    private Vector3 originPos;
    private Vector3 lowPos;

    private void Start()
    {
        originPos = transform.position;
        lowPos = originPos + Vector3.down * moveDistance;

        StartCoroutine(WaterLoop());
    }

    private IEnumerator WaterLoop()
    {
        while (true)
        {
            // Move down and enable platform collisions.
            yield return MoveTo(lowPos);
            SetCollision(true);
            yield return new WaitForSeconds(waitTime);

            // Move back up and disables the collision.
            yield return MoveTo(originPos);
            SetCollision(false); 
            yield return new WaitForSeconds(waitTime);
        }
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        while (transform.position != target)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void SetCollision(bool enabled)
    {
        if (tilemapCollider != null) tilemapCollider.enabled = enabled;
        if (compositeCollider != null) compositeCollider.enabled = enabled;
    }
}
