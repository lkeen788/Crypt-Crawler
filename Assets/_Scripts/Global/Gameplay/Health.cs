using System;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour, IDamageable
{
    //gameboject will need to start with base health and update its current health
    [SerializeField] public float baseHealth;
    [SerializeField] public float currentHealth;

    [SerializeField] private float healthRegenRate = 0.007f;
    [SerializeField] private float combatHealthRegenRate = 0.0049f;

    PlayerController playerController;
    PlayerAttackController playerAttackController;

    private SceneChanger sceneChanger;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //baseHealth = 100f;
        currentHealth = baseHealth;

        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        playerAttackController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerAttackController>();

        if(SceneManager.GetActiveScene().name != "Dev Testing")
        {
        sceneChanger = GameObject.FindGameObjectWithTag("Entrance").GetComponent<SceneChanger>();

        }
    }
    

    // Update is called once per frame
    void Update()
    {
        // health will regenerate overtime outside combat retiurning to a value EQUAL to baseHealth
        if(currentHealth < baseHealth)
        {
            currentHealth += baseHealth * healthRegenRate * Time.deltaTime;
            //Debug.Log("Health now at: " + currentHealth);

            //keep health form going above max and below 0f
            currentHealth = Mathf.Clamp(currentHealth, 0f, baseHealth);
        }

        if(currentHealth <= 0)
        {
            Die();
        }
        
    }

    public void Damage(float amount)
    {
        if(currentHealth > 0)
        {
            if (gameObject.CompareTag("Player"))
            {
                if(!playerAttackController.isBlocking)
                {
                    currentHealth = currentHealth - amount;
                }
            }
            else
            {
                currentHealth = currentHealth - amount;
            }
        }
    }

    void Die()
    {
        if (!CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        else
        {
            //gameObject.SetActive(false);

            string currentSceneName = "BaseCamp";
            SceneManager.LoadScene(currentSceneName);
        }

        if (CompareTag("Enemy"))
        {
            playerAttackController.lastAttackedEnemy = null;
        }
    }
}
