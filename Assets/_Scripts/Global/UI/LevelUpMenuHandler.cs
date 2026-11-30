using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Search;
using Unity.VisualScripting;

public class LevelUpMenuHandler : MonoBehaviour
{
    // I will need to create a menu that oauses teh gameplay when opened. 
    // This menu will have the players current total gold along with current values 
    // for each of his stats

    private PlayerController playerController;
    private PlayerInventory playerInventory;
    private Health playerHealth;
    private PlayerStats playerStats;

    // UI - Text 
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI healthButtonText;
    public TextMeshProUGUI attackText;
    public TextMeshProUGUI attackButtonText;
    public TextMeshProUGUI staminaText;
    public TextMeshProUGUI staminaButtonText;
    //public TextMeshProUGUI blessingsText;

    // UI - Buttons
    public Button increaseAttackButton;
    public Button increaseHealthButton;
    public Button increaseStaminaButton;


    // Modifier Costs
    [SerializeField] public Dictionary<string, int> itemCosts = new Dictionary<string, int>();
    
    [Header("Player Stats Increase Cost")]
    [SerializeField] private int healthModifierCost;
    [SerializeField] private int staminaModifierCost;
    [SerializeField] private int attackModifierCost;

    private bool hasGold;

    void Start()
    {
        //gameObject.SetActive(false);

        playerStats = FindAnyObjectByType<PlayerStats>().GetComponent<PlayerStats>();
        playerInventory = FindAnyObjectByType<PlayerInventory>().GetComponentInParent<PlayerInventory>();
        playerHealth = GameObject.FindWithTag("Player").GetComponent<Health>();

        hasGold = false;

        itemCosts.Add("Attack", attackModifierCost);
        itemCosts.Add("Health", healthModifierCost);
        itemCosts.Add("Stamina", staminaModifierCost);

    }

    // Update is called once per frame
    void Update()
    {
        // Attack
        SetStatString("Attack", attackText, attackButtonText, increaseAttackButton, playerStats.AttackCurrent.ToString());
        // Health
        SetStatString("Health", healthText, healthButtonText, increaseHealthButton, playerStats.MaxHealth.ToString());
        // Stamina
        SetStatString("Stamina", staminaText, staminaButtonText, increaseStaminaButton, playerStats.MaxStamina.ToString());
        
    }


    void SetStatString(string statName, TextMeshProUGUI statText, TextMeshProUGUI buttonText, Button increaseStatButton, string playerStat)
    {
        buttonText.text = "+ " + statName + " - " + itemCosts[statName] + " Gold";
        statText.text = statName + ": " + playerStat;
        increaseStatButton.interactable = playerInventory.goldCollected >= itemCosts[statName] ? true : false;
    }


    public void IncreaseHealth()
    {
        playerStats.ChangeCurrentMaxHealth(10f);
        Debug.Log("Level Handler - Health Increase by 10f");
    }
    
    public void IncreaseAttack()
    {
        playerStats.ChangeCurrentMaxAttack(5f);
    }
    
    public void IncreaseStamina()
    {
        playerStats.ChangeCurrentMaxStamina(10f);
    }
    

}
