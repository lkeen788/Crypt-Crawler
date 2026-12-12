using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerAttackController))]
public class PlayerHealth : Health
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerAttackController playerAttCon;

    private SceneTransitioner sceneTransitioner;

    public event Action<float,float> OnPlayerHealthChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        // playerStats = GetComponent<PlayerStats>();
        // playerController = GetComponent<PlayerController>();
        // playerAttCon = GetComponent<PlayerAttackController>();
        BaseHealth = playerStats.MaxHealth;

        OnPlayerHealthChanged?.Invoke(CurrentHealth, playerStats.MaxHealth);

        if(SceneManager.GetActiveScene().name != "Dev Testing")
        {
            sceneTransitioner = FindAnyObjectByType<SceneTransitioner>().GetComponent<SceneTransitioner>();

        }
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if(CurrentHealth < BaseHealth)
        {
            OnPlayerHealthChanged?.Invoke(CurrentHealth, playerStats.MaxHealth);
            CurrentHealth += BaseHealth * healthRegenRate * Time.deltaTime;
            //Debug.Log("Health now at: " + currentHealth);

            //keep health form going above max and below 0f
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, BaseHealth);
        }
    }


    private void OnEnable()
    {
            playerStats.OnHealthChanged += UpdateHealth;
            Debug.Log("PLayer Health - subscribed to update Health");
    }

    private void OnDisable()
    {
            playerStats.OnHealthChanged -= UpdateHealth;
            Debug.Log("PLayer Health - un-subscribed to update Health");
    }

    private void UpdateHealth(float current, float max)
    {

        BaseHealth = max;
        Debug.Log("PLayer Health - base health = " + max);
        CurrentHealth = current;
        Debug.Log("PLayer Health - current health = " + current);
        OnPlayerHealthChanged?.Invoke(CurrentHealth, BaseHealth);
        Debug.Log("PLayer Health - Invoke On player health changed");

    }

    public override void Damage(float amount)
    {

        if (gameObject.CompareTag("Player"))
            {
                if(!playerAttCon.isBlocking)
                {
                    CurrentHealth = Mathf.Clamp(CurrentHealth - amount, 0, playerStats.MaxHealth);
                    OnPlayerHealthChanged?.Invoke(CurrentHealth, playerStats.MaxHealth);
                }
            }
    }

    public override void Die()
    {
        base.Die();
        sceneTransitioner.StartTransition("BaseCamp");
    }
}
