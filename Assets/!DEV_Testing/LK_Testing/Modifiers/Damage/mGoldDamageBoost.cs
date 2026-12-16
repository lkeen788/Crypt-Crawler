using UnityEngine;
[CreateAssetMenu(fileName = "mGoldDamageBoost", menuName = "Modifiers/mGoldDamageBoost")]
public class mGoldDamageBoost : ModifierBase
{
    PlayerInventory playerInventory;


    public override float OnHit(float damage)
    {
        playerInventory = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();

        int gold = playerInventory.goldCollected;
        Debug.Log("current gold: " + gold);
        int addedDamage = gold / 50;

        float damageToDeal = damage + addedDamage;
        Debug.Log("dealt damage: " + damageToDeal);

        return damageToDeal;
    }

    

}
