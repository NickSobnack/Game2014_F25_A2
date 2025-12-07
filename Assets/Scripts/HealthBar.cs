using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject character;
    Slider healthBar;
    ICombatant combatant => character.GetComponent<ICombatant>();

    void Start()
    {
        healthBar = GetComponentInChildren<Slider>();
        healthBar.maxValue = combatant.GetMaxHealth();
        healthBar.value = combatant.GetCurrentHealth();
    }
    
    void Update()
    {
        healthBar.value = combatant.GetCurrentHealth();
    }
    
}
