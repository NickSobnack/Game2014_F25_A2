using UnityEngine;

public class Plank : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerMovement playerMovement;
    private BoxCollider2D boxCollider;
    
    void Start()
    {
        playerMovement = FindObjectOfType<PlayerMovement>();
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.enabled = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (playerMovement.GetFootPosition().y > transform.position.y)
            boxCollider.enabled = true;
        else
            boxCollider.enabled = false;
            
    }
}
