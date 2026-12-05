using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "mExtraDamage", menuName = "Modifiers/Extra Damage")]
public class mExtraDamage : ModiferBase
{
    [SerializeField] private float extraDamage;

    public override void OnSwing()
    {
        
    }

    public override void OnHit(GameObject enemy)
    {
        enemy.GetComponent<Health>().Damage(extraDamage);
    }
}