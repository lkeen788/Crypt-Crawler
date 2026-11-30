using System.Buffers.Text;
using Unity.VisualScripting;
using UnityEngine;

public class LootableObject : InteractableObject
{
    private PlayerInventory playerInventory;

    private PlayerStats playerStats;

    protected override void Start()
    {
        base.Start();

    }

    public override void Interact()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>().GetComponent<PlayerInventory>();
        playerStats = FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>();
        base.Interact();

        //playerInventory.IncreaseTotalGold();
        playerStats.IncreaseTotalGold();
    }


}
