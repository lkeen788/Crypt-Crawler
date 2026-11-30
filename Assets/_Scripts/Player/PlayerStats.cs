using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private PlayerBaseStats baseStats;
    public static PlayerStats Instance {get; private set;}


    /* I need to rethink how I am operating this script. Currently I am using each script outside as the base,
         then setting this one, then sending it to set the other scripts value. What I should be doing is changing
         the stat here when it is upgraded then, making a call from the health script for instacne to pull teh value when needed.
         Rather than constantly updating these values with the current outside values*/

    [Header("Player Stats")]
    public float MaxHealth { get; private set; }
    public event Action<float, float> OnHealthChanged;
    public float MaxStamina { get; private set; }
    public event Action<float, float> OnStaminaChanged;
    public float AttackCurrent { get; private set; }
    public event Action<float> OnAttackDamageChanged;
    public int GoldCurrent { get; private set; }
    public event Action<int> OnGoldChanged;

    

    [SerializeField] private LevelUpMenuHandler levelUpMenuHandler;


    void Awake()
    {
        MaxHealth = baseStats.maxHealth;
        OnHealthChanged?.Invoke(MaxHealth,MaxHealth);
        MaxStamina = baseStats.maxStamina;
        OnStaminaChanged?.Invoke(MaxStamina,MaxStamina);
        AttackCurrent = baseStats.attackDamage;
        OnAttackDamageChanged?.Invoke(AttackCurrent);
        GoldCurrent = baseStats.goldCollected;
        OnGoldChanged?.Invoke(GoldCurrent);

        if(SceneManager.GetActiveScene().name == "SafeZone" || SceneManager.GetActiveScene().name.Contains("Dev Testing"))
        {
            levelUpMenuHandler = FindAnyObjectByType<MenuOpener>().GetComponentInChildren<LevelUpMenuHandler>();
        }
    }

    public void SetValuesOnSpawn()
    {
        Debug.Log("Scene Name: " + SceneManager.GetActiveScene().name);
        //can not refernce it in the dungeon scenes, will need to handle better
        if(SceneManager.GetActiveScene().name == "SafeZone" || SceneManager.GetActiveScene().name.Contains("Dev Testing"))
        {
            levelUpMenuHandler = FindAnyObjectByType<MenuOpener>().GetComponentInChildren<LevelUpMenuHandler>();
        }

        
    }
    

    // Health
    public void ChangeCurrentMaxHealth(float amount)
    {
        MaxHealth += amount;
        Debug.Log("Player Stats - max health increased by: " + amount);
        SubtractGold(levelUpMenuHandler.itemCosts["Health"]);
        
        OnHealthChanged?.Invoke(MaxHealth, MaxHealth);
        Debug.Log("PLayer Stats - Invoked onHealthChanged");
    }
    

    // Stamina
    public void ChangeCurrentMaxStamina(float amount)
    {
        MaxStamina += amount;
        SubtractGold(levelUpMenuHandler.itemCosts["Stamina"]);
        OnStaminaChanged?.Invoke(MaxStamina, MaxStamina);
    }

    // Attack
    public void ChangeCurrentMaxAttack(float amount)
    {
        AttackCurrent += amount;
        SubtractGold(levelUpMenuHandler.itemCosts["Attack"]);
        OnAttackDamageChanged?.Invoke(AttackCurrent);
    }

    public void IncreaseTotalGold()
    {
        GoldCurrent += UnityEngine.Random.Range(5, 101);
        OnGoldChanged?.Invoke(GoldCurrent);
        //SaveSystem.Save("stats");
    }

    private void SubtractGold(int amount)
    {
        GoldCurrent -= amount;
        OnGoldChanged?.Invoke(GoldCurrent);
        Debug.Log("Player Stats - subtracted gold");
    }


    public void Save(ref PlayerStatsData data)
    {
        data.attackDamage = AttackCurrent;
        data.stamina = MaxStamina; 
        data.health = MaxHealth;
        data.goldCollected = GoldCurrent;
    }

    public void Load(PlayerStatsData data)
    {
        AttackCurrent = data.attackDamage;
        MaxStamina = data.stamina;
        MaxHealth = data.health;
        GoldCurrent = data.goldCollected;

    }

  
}

[System.Serializable]
public struct PlayerStatsData
{
    public float attackDamage;
    public float stamina;
    public float attackSpeed;
    public float health;
    public int goldCollected;
}
