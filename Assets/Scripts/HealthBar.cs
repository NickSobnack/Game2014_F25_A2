using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    Slider healthBar;
    float maxHealth = 50f;

    int maxLives = 3;
    int currentLives;

    void Start()
    {
        healthBar = GetComponentInChildren<Slider>();
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;

        currentLives = maxLives;
    }

    public void TakeDamage(float damageAmount)
    {
        healthBar.value = Mathf.Clamp(healthBar.value - damageAmount, 0, maxHealth);

        if (healthBar.value <= 0)
        {
            LoseLife();
        }
    }

    public void HealDamage(float healAmount)
    {
        healthBar.value = Mathf.Clamp(healthBar.value + healAmount, 0, maxHealth);
    }

    public void LoseLife()
    {
        currentLives--;
        Debug.Log("Life lost, remaining lives: " + currentLives);

        if (currentLives > 0)
        {
            ResetHealth();
        }
        else
        {
            GameOver();
        }
    }

    void ResetHealth()
    {
        healthBar.value = maxHealth;
    }

    public int CurrentLives
    {
        get { return currentLives; }
    }


    void GameOver()
    {
        Debug.Log("Game over!");
    }
}
