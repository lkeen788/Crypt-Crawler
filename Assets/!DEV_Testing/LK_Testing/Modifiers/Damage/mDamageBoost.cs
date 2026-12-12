using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "mDamageBoost", menuName = "Modifiers/mDamageBoost")]
public class DamageBoost : ModifierBase
{
    [SerializeField] private int currentFloor;

    [SerializeField] private float extraDamage;


    // void Awake()
    // {
    //     extraDamage = Random.Range(1,10);
    // }

    public override float OnHit(float damage)
    {
        
        float totalDamage = damage + extraDamage;

        return totalDamage;
    }
}