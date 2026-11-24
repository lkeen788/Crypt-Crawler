using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Player Stats")]
    public float healthCurrent;
    public float attackSpeedCurrent;
    public float staminaCurrent;
    public float attackCurrent;
    //public float blessingsCurrent;
    public int goldCollectedCurrent;



    //DEv Note: disabled gold gui display in GUi Tests, 
    // need to add the ability to sewt the refrence to teh player afte rthe player spawns in.

    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerAttackController playerAttackController;
    [SerializeField] private PlayerInventory playerInventory;

    private Health playerHealth;


    [SerializeField] private LevelUpMenuHandler levelUpMenuHandler;


    void Awake()
    {
        DontDestroyOnLoad(gameObject);

        //SaveSystem.Load();
    }

    public void SetValuesOnSpawn()
    {
        Debug.Log("Scene Name: " + SceneManager.GetActiveScene().name);
        //can not refernce it in the dungeon scenes, will need to handle better
        if(SceneManager.GetActiveScene().name == "SafeZone")
        {
            levelUpMenuHandler = FindAnyObjectByType<LevelUpMenuHandler>().GetComponentInChildren<LevelUpMenuHandler>();
        }

        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        playerAttackController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAttackController>();
        playerInventory = FindAnyObjectByType<PlayerInventory>().GetComponent<PlayerInventory>();
        
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        healthCurrent = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>().baseHealth;

        staminaCurrent = playerAttackController.baseStamina;
        attackCurrent = playerAttackController.attackDamage;
        attackSpeedCurrent = playerAttackController.attackSpeed;
        goldCollectedCurrent = playerInventory.goldCollected;
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // levelUpMenuHandler = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<LevelUpMenuHandler>();
        // playerController = GetComponent<PlayerController>();
        // playerAttackController = GetComponent<PlayerAttackController>();
        // //playerInventory = GetComponent<PlayerInventory>();
        // playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();

        // Current player stats values
        //healthCurrent = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>().baseHealth;
        // staminaCurrent = playerAttackController.baseStamina;
        // attackCurrent = playerAttackController.attackDamage;
        // attackSpeedCurrent = playerAttackController.attackSpeed;
        //blessingsCurrent

        // Change


    }

    void Update()
    {
        attackCurrent = playerAttackController.attackDamage;


        healthCurrent = playerHealth.baseHealth;
        //playerHealth.currentHealth = healthCurrent;


        staminaCurrent = playerAttackController.baseStamina;
        //playerController.currentStamina = staminaCurrent;

        attackSpeedCurrent = playerAttackController.attackSpeed;

        goldCollectedCurrent = playerInventory.goldCollected;
    }


    // Health
    public void ChangeHealthModifier(float amount)
    {
        playerHealth.baseHealth += amount;
        playerInventory.goldCollected -= levelUpMenuHandler.itemCosts["Health"];
        playerHealth.currentHealth = playerHealth.baseHealth;

    }
    
    // Defense
    public void ChangeAttackSpeedModifier(float amount)
    {
        playerAttackController.attackSpeed -= amount;
        playerInventory.goldCollected -= levelUpMenuHandler.itemCosts["AttackSpeed"];
    }

    // Stamina
    public void ChangeStaminaModifier(float amount)
    {
        playerAttackController.baseStamina += amount;
        playerInventory.goldCollected -= levelUpMenuHandler.itemCosts["Stamina"];
    }

    // Attack
    public void ChangeAttackModifier(float amount)
    {
        playerAttackController.attackDamage += amount;
        playerInventory.goldCollected -= levelUpMenuHandler.itemCosts["Attack"];

}

    // Blessings
    public void ChangeBlessingModifier(float amount)
    {
    }


    public void Save(ref PlayerStatsData data)
    {
        data.attackDamage = attackCurrent;
        data.stamina = staminaCurrent; 
        data.attackSpeed = attackSpeedCurrent;
        data.health = healthCurrent;
        data.goldCollected = goldCollectedCurrent;
    }

    public void Load(PlayerStatsData data)
    {
        playerAttackController.attackDamage = data.attackDamage;
        playerAttackController.baseStamina = data.stamina;
        playerAttackController.attackSpeed = data.attackSpeed;
        playerHealth.baseHealth = data.health;
        playerInventory.goldCollected = data.goldCollected;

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
