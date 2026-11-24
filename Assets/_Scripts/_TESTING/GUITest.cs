using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEditor.Build.Content;

public class GUITest : MonoBehaviour
{
    // Player Testing
    GameObject player;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerAttackController playerAttackController;
    [SerializeField] private Health playerHealthScript;
    [SerializeField] float playerCurrentHealth;
    [SerializeField] float playerStamina;
    [SerializeField] PlayerStats playerStats;
    [SerializeField] PlayerInventory playerInventory;
    [SerializeField] int playerGold;


    // Enemy Testing
    [SerializeField] GameObject currentEnemyObj;
    [SerializeField] Health enemyHealthScript;
    [SerializeField] float currentEnemyHealth;

    [Header("UI Reference")]
    public TextMeshProUGUI hudText;

    //Level Testing
    [SerializeField] SceneTransitioner sceneTransitioner;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerHealthScript = player.GetComponent<Health>();
        playerController = player.GetComponent<PlayerController>();
        playerInventory = FindAnyObjectByType<PlayerInventory>().GetComponent<PlayerInventory>();
        playerAttackController = player.GetComponent<PlayerAttackController>();
        sceneTransitioner = FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>();
    }


    void Update()
    {
        playerCurrentHealth = playerHealthScript.currentHealth;
        playerStamina = playerAttackController.currentStamina;

        playerGold = playerInventory.goldCollected;

        currentEnemyObj = playerAttackController.lastAttackedEnemy;

        

        if(currentEnemyObj != null)
        {
            enemyHealthScript = currentEnemyObj.GetComponent<Health>();
            currentEnemyHealth = enemyHealthScript.currentHealth;
        }
        else
        {
            
            enemyHealthScript = null;
            currentEnemyObj = null;
            currentEnemyHealth = 0;
        }


         UpdateHUDDisplay();
        
    }


    // void OnGUI()
    // {
    //     int playerHealthInt = (int)playerCurrentHealth;
    //     string playerHealthStr = playerHealthInt.ToString();
    //     GUI.Box 
    //     (
    //         new Rect (10,10,150,250), 
    //         "Player Health:\n" + playerHealthStr + 
    //         "\n\n" + 
    //         "Current Enemy Health: \n" + currentEnemyHealth + 
    //         "\n\n" + 
    //         "Player Stamina: \n" + playerStamina + 
    //         "\n\n" + 
    //         //"Blocking State: \n" + playerController.isBlocking + 
    //         //"\n\n" +
    //         //"Defense Broke State: \n" + playerController.isBlockBroken + 
    //         //"\n\n" +
    //         "Gold: \n" + playerGold
    //     );
        
    // }

    // rewritten with help of ai search on google
    void UpdateHUDDisplay()
    {
        if (hudText == null) return;

        int playerHealthInt = (int)playerCurrentHealth;
        string playerHealthStr = playerHealthInt.ToString();

        // Using string interpolation for cleaner formatting
        hudText.text = $"Player Health:\n{playerHealthStr}\n\n" +
                       $"Current Enemy Health:\n{currentEnemyHealth}\n\n" +
                       $"Player Stamina:\n{playerStamina}\n\n" +
                       $"Current Levels:\n{sceneTransitioner.currentLevelComplete}\n\n" + 
                       $"Gold:\n{playerGold}";
    }
}
