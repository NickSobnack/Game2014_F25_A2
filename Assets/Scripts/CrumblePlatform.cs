using UnityEngine;
using System.Collections;

public class CrumblePlatform : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] private float crumbleDelay = 1f;    
    [SerializeField] private float shakeDuration = 0.5f;   // Shake duration.
    [SerializeField] private float shakeMagnitude = 0.05f; // Shake intensity.
    [SerializeField] private float respawnTimer = 3f;   

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector3 startPos;

    private bool isCrumbling = false;
    [SerializeField] private bool willRespawn = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        startPos = transform.position;

        rb.bodyType = RigidbodyType2D.Static; 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isCrumbling && collision.collider.CompareTag("Player"))
        {
            isCrumbling = true; 
            StartCoroutine(PlatformCrumbling());
        }
    }

    private IEnumerator PlatformCrumbling()
    {
        transform.position = startPos;

        yield return new WaitForSeconds(crumbleDelay);

        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            transform.position = startPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        yield return new WaitForSeconds(0.5f);

        if (willRespawn)
        {
            yield return new WaitForSeconds(respawnTimer);
            ResetPlatform();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void ResetPlatform()
    {
        //Reset platform properties when it respawns.
        rb.bodyType = RigidbodyType2D.Static;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = startPos;
        col.enabled = true;
        isCrumbling = false; 
    }
}
