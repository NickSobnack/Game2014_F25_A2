using UnityEngine;

public interface ICombatant
{
    public void Death();
    public void Attack();
    public void Hurt();
    public float GetCurrentHealth();
    public float GetMaxHealth();
}
