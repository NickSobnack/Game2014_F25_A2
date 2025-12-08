using UnityEngine;

public class Chest : MonoBehaviour
{
    private SpriteRenderer sr;
    private Collider2D col;
    [SerializeField] private Sprite openSprite;
    private bool isOpen = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isOpen && collision.gameObject.CompareTag("Player"))
        {
            OpenChest();
        }
    }

    void OpenChest()
    {
        isOpen = true;
        GameManager.Instance.AddScore(10);
        sr.sprite = openSprite;
        col.enabled = false;
        SoundManager.instance.PlaySoundFX(0);
    }
}