using System.Buffers.Text;
using Unity.VisualScripting;
using UnityEngine;

public class LootableObject : InteractableObject
{
    private PlayerInventory playerInventory;

    protected override void Start()
    {
        base.Start();

    }

    public override void Interact()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>().GetComponent<PlayerInventory>();
        base.Interact();

        playerInventory.IncreaseTotalGold();
    }


}
