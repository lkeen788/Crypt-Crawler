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
        currentHealth = baseHealth;
    }
    

    // Update is called once per frame
    protected virtual void Update()
    {
        if(currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void Damage(float amount)
    {
        if(currentHealth > 0)
        {
            currentHealth = currentHealth - amount;
        }
    }


    protected virtual void Die()
    {
        Destroy(gameObject);  
    }
}
