using UnityEngine;

public interface IDamageable
{
    public void Damage(float damageAmount);
    public void Die();

    public float BaseHealth { get; set; }

    public float CurrentHealth { get; set;}
}
