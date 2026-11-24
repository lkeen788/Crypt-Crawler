using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    // This will handle the constant calculation of the players
    // gold reserve throughout the game.

    [SerializeField] public int goldCollected;
    //[SerializeField] private int currentGoldCollected;


    void Start()
    {

    }

    void Update()
    {

        if(goldCollected < 0)
        {
            goldCollected = 0;
        }

    }


    public void IncreaseTotalGold()
    {
        goldCollected += Random.Range(5, 101);
        SaveSystem.Save("stats");
    }

    // public void Save(ref PlayerInventoryData data)
    // {
    //     data.goldCollected = goldCollected;
    // }

    // public void Load(PlayerInventoryData data)
    // {
    //     goldCollected = data.goldCollected;

    // }


}

[System.Serializable]
public struct PlayerInventoryData
{
    public int goldCollected;
}

