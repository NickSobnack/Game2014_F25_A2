using UnityEngine;

public class BouncyPlatform : MonoBehaviour
{
    [SerializeField] private float springForce = 15f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.collider.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 0f);
                playerRb.AddForce(Vector2.up * springForce, ForceMode2D.Impulse);
            }
        }
    }
}
