using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    // This will handle the constant calculation of the players
    // gold reserve throughout the game.

    [SerializeField] public int goldCollected;
    //[SerializeField] private int currentGoldCollected;

    PlayerStats playerStats;
    public event Action<int> OnGoldChanged;

    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        goldCollected = playerStats.GoldCurrent;
        OnGoldChanged?.Invoke(goldCollected);
    }


    void Start()
    {
        goldCollected = playerStats.GoldCurrent;

    }



    // public void IncreaseTotalGold()
    // {
    //     goldCollected += UnityEngine.Random.Range(5, 101);
    //     //SaveSystem.Save("stats");
    // }

    private void OnEnable()
    {
        playerStats.OnGoldChanged += UpdateGold;
    }

    private void OnDisable()
    {
        playerStats.OnGoldChanged -= UpdateGold;
    }

    private void UpdateGold(int current)
    {
        goldCollected = current;
    }

    public void Save(ref PlayerInventoryData data)
    {
        data.goldCollected = goldCollected;
    }

    public void Load(PlayerInventoryData data)
    {
        goldCollected = data.goldCollected;

    }


}

[System.Serializable]
public struct PlayerInventoryData
{
    public int goldCollected;
}

