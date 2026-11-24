using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.Search;

public class LevelUpMenuHandler : MonoBehaviour
{
    // I will need to create a menu that oauses teh gameplay when opened. 
    // This menu will have the players current total gold along with current values 
    // for each of his stats

    private PlayerController playerController;
    private PlayerInventory playerInventory;

    private PlayerStats playerStats;

    // UI - Text 
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI healthButtonText;
    public TextMeshProUGUI attackText;
    public TextMeshProUGUI attackButtonText;
    public TextMeshProUGUI attackSpeedText;
    public TextMeshProUGUI attackSpeedButtonText;
    public TextMeshProUGUI staminaText;
    public TextMeshProUGUI staminaButtonText;
    //public TextMeshProUGUI blessingsText;

    // UI - Buttons
    public Button increaseAttackButton;
    public Button increaseHealthButton;
    public Button increaseStaminaButton;
    public Button increaseAttackSpeedButton;
    //public Button increaseBlessingsButton;


    // Modifier Costs
    [SerializeField] public Dictionary<string, int> itemCosts = new Dictionary<string, int>();
    
    [Header("Player Stats Increase Cost")]
    [SerializeField] private int healthModifierCost;
    [SerializeField] private int attackSpeedCost;
    [SerializeField] private int staminaModifierCost;
    [SerializeField] private int attackModifierCost;
    //[SerializeField] private int blessingsModifierCost;

    private bool hasGold;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //gameObject.SetActive(false);

        playerStats = FindAnyObjectByType<PlayerStats>().GetComponentInParent<PlayerStats>();
        playerInventory = FindAnyObjectByType<PlayerInventory>().GetComponentInParent<PlayerInventory>();

        hasGold = false;

        itemCosts.Add("Attack", attackModifierCost);
        itemCosts.Add("Health", healthModifierCost);
        itemCosts.Add("Stamina", staminaModifierCost);
        itemCosts.Add("AttackSpeed", attackSpeedCost);
        //itemCosts.Add("Blessings", 10);

    }

    // Update is called once per frame
    void Update()
    {
        // Attack
        SetStatString("Attack", attackText, attackButtonText, increaseAttackButton, playerStats.attackCurrent.ToString());
        // Health
        SetStatString("Health", healthText, healthButtonText, increaseHealthButton, playerStats.healthCurrent.ToString());
        // Defense
        SetStatString("AttackSpeed", attackSpeedText, attackSpeedButtonText, increaseAttackSpeedButton, playerStats.attackSpeedCurrent.ToString());
        // Stamina
        SetStatString("Stamina", staminaText, staminaButtonText, increaseStaminaButton, playerStats.staminaCurrent.ToString());
        
        // attackButtonText.text = "Increase Attack - " + itemCosts["Attack"] + " Gold";
        // attackText.text = "Attack: " + playerStats.attackCurrent.ToString();
        // increaseAttackButton.interactable = playerInventory.goldCollected >= itemCosts["Attack Cost"] ? true : false;
        
        
    }


    void SetStatString(string statName, TextMeshProUGUI statText, TextMeshProUGUI buttonText, Button increaseStatButton, string playerStat)
    {
        buttonText.text = "+ " + statName + " - " + itemCosts[statName] + " Gold";
        statText.text = statName + ": " + playerStat;
        increaseStatButton.interactable = playerInventory.goldCollected >= itemCosts[statName] ? true : false;
    }


    public void IncreaseHealth()
    {
        playerStats.ChangeHealthModifier(10f);
    }
    
    public void IncreaseAttack()
    {
        playerStats.ChangeAttackModifier(5f);
    }
    
    public void IncreaseStamina()
    {
        playerStats.ChangeStaminaModifier(10f);
    }
    
    public void IncreaseAttackSpeed()
    {
        playerStats.ChangeAttackSpeedModifier(0.1f);
    }
}
