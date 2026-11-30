using System;
using System.Collections;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour, IDamageable
{
    //gameboject will need to start with base health and update its current health
    public float baseHealth;
    public float currentHealth;

    //public event Action<float,float> OnPlayerHealthChanged;

    [SerializeField] protected float healthRegenRate = 0.007f;
    [SerializeField] protected float combatHealthRegenRate = 0.0049f;

    // PlayerController playerController;
    // PlayerStats playerStats;
    // PlayerAttackController playerAttackController;

    //private SceneTransitioner sceneTransitioner;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        baseHealth = 100f;
        // if (gameObject.CompareTag("Player"))
        // {
        //     //playerStats = GetComponent<PlayerStats>();
        //     //playerController = GetComponent<PlayerController>();
        //     //playerAttackController = GetComponent<PlayerAttackController>();
        //     //baseHealth = playerStats.MaxHealth;
        // }
        // else
        // {
        //     //baseHealth = 100f;
        // }

         currentHealth = baseHealth;

        //OnPlayerHealthChanged?.Invoke(currentHealth, playerStats.MaxHealth);
        // if(SceneManager.GetActiveScene().name != "Dev Testing")
        // {
        //     sceneTransitioner = FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>();

        // }
    }
    

    // Update is called once per frame
    protected virtual void Update()
    {
        // health will regenerate overtime outside combat retiurning to a value EQUAL to baseHealth
        // if(currentHealth < baseHealth)
        // {
        //     OnPlayerHealthChanged?.Invoke(currentHealth, playerStats.MaxHealth);
        //     currentHealth += baseHealth * healthRegenRate * Time.deltaTime;
        //     //Debug.Log("Health now at: " + currentHealth);

        //     //keep health form going above max and below 0f
        //     currentHealth = Mathf.Clamp(currentHealth, 0f, baseHealth);
        // }

        if(currentHealth <= 0)
        {
            Die();
        }
        
    }

    // private void OnEnable()
    // {
    //         playerStats.OnHealthChanged += UpdateHealth;
    //         Debug.Log("PLayer Health - subscribed to update Health");
    // }

    // private void OnDisable()
    // {
    //         playerStats.OnHealthChanged -= UpdateHealth;
    //         Debug.Log("PLayer Health - un-subscribed to update Health");
    // }

    // private void UpdateHealth(float current, float max)
    // {

    //     baseHealth = max;
    //     Debug.Log("PLayer Health - base health = " + max);
    //     currentHealth = current;
    //     Debug.Log("PLayer Health - current health = " + current);
    //     OnPlayerHealthChanged?.Invoke(currentHealth, baseHealth);
    //     Debug.Log("PLayer Health - Invoke On player health changed");

    // }


    public virtual void Damage(float amount)
    {
        if(currentHealth > 0)
        {
            // if (gameObject.CompareTag("Player"))
            // {
            //     if(!playerAttackController.isBlocking)
            //     {
            //         currentHealth = Mathf.Clamp(currentHealth - amount, 0, playerStats.MaxHealth);
            //         OnPlayerHealthChanged?.Invoke(currentHealth, playerStats.MaxHealth);
            //     }
            // }
            // else
            // {
            //     currentHealth = currentHealth - amount;
            // }
            currentHealth = currentHealth - amount;
        }
    }


    protected virtual void Die()
    {
        

        if (!CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        // else
        // {
        //     //gameObject.SetActive(false);

        //     sceneTransitioner.StartTransition("BaseCamp");
        // }

        // if (CompareTag("Enemy"))
        // {
        //     //playerAttackController.lastAttackedEnemy = null;
        // }
    }
}
