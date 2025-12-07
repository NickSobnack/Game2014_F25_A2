using UnityEngine;

public interface ICombatant
{
    public void Hurt(float damage);
    public float GetCurrentHealth();
    public float GetMaxHealth();
}
