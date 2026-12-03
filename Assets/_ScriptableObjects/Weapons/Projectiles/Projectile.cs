using UnityEngine;

[CreateAssetMenu(fileName = "Projectile", menuName = "Scriptable Objects/Projectile")]
public class Projectile : ScriptableObject
{
    public float damage = 5f;
    public float travelSpeed = 10f;
    public float decayTime = 500f;
}
