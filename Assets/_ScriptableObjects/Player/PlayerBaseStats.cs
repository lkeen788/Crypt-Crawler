using UnityEngine;

[CreateAssetMenu(fileName = "PlayerBaseStats", menuName = "Scriptable Objects/PlayerBaseStats")]
public class PlayerBaseStats : ScriptableObject
{
    public float maxHealth = 100f;
    public float maxStamina = 100f;
    public int attackDamage = 15;

    public int goldCollected = 0;
}
