using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int scoreValue = 1;        
    public float rotationSpeed = 300f;  

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // To-add increment score
            GameManager gameManager = GameManager.Instance; 
            gameManager.AddScore(scoreValue);
            SoundManager.instance.PlaySoundFX(0);
            Destroy(gameObject);
        }
    }
}
