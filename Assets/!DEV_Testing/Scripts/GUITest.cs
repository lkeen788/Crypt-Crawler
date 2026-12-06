using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEditor.Build.Content;

public class GUITest : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerAttackController playerAttackController;
    [SerializeField] private PlayerInventory playerInventory;


    [Header("UI Reference")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI staminaText;
    public TextMeshProUGUI attackDamageText;
    public TextMeshProUGUI goldText;


    //Level Testing
    [SerializeField] SceneTransitioner sceneTransitioner;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        if (player)
        {
            healthText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[0];
            staminaText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[1];
            attackDamageText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[3];
            goldText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[2];
        }

        
        // playerStats = GetComponent<PlayerStats>();
        // playerHealth = GetComponent<PlayerHealth>();
        // playerAttackController = GetComponent<PlayerAttackController>();
        // playerInventory = GetComponent<PlayerInventory>();
    }

    public void InitializePlayerReferences()
    {
        healthText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[0];
        staminaText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[1];
        attackDamageText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[3];
        goldText = GameObject.FindGameObjectWithTag("PlayerCanvas").GetComponentsInChildren<TextMeshProUGUI>()[2];
    }

    private void OnEnable()
    {
        
        playerHealth.OnPlayerHealthChanged += UpdateHealthUI;
        playerAttackController.OnStaminaChanged += UpdateStaminaUI;
        playerStats.OnAttackDamageChanged += UpdateAttackUI;
        playerStats.OnGoldChanged += UpdateGoldhUI;

    }

    private void OnDisable()
    {
        playerHealth.OnPlayerHealthChanged -= UpdateHealthUI;
        playerAttackController.OnStaminaChanged -= UpdateStaminaUI;
        playerStats.OnAttackDamageChanged -= UpdateAttackUI;
        playerStats.OnGoldChanged -= UpdateGoldhUI;
    }

    private void UpdateHealthUI(float current, float max)
    {
        healthText.text = $"HP: {Mathf.CeilToInt(current)} / {max}";
    }

    private void UpdateStaminaUI(float current, float max)
    {
        staminaText.text = $"Stamina: {Mathf.CeilToInt(current)} / {max}";
    }



    private void UpdateGoldhUI(int newGold)
    {
        goldText.text = $"Gold: {newGold}";
    }
     private void UpdateAttackUI(float newAttack)
    {
        attackDamageText.text = $"Attack Damage: {newAttack}";
    }

}
